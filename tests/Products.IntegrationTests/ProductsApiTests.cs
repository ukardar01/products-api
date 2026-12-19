using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using FluentAssertions;
using Microsoft.IdentityModel.Tokens;
using Products.Application.Auth;
using Products.Application.Products;

namespace Products.IntegrationTests;

public class ProductsApiTests : IClassFixture<ProductsApiFactory>
{
    private readonly HttpClient _client;

    public ProductsApiTests(ProductsApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_is_available_without_a_token()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Headers.Contains("X-Correlation-ID").Should().BeTrue();
    }

    [Fact]
    public async Task Product_list_requires_authentication()
    {
        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Create_product_requires_authentication()
    {
        var response = await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("Hat", "Red", 10m, null));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_creates_a_user_who_can_log_in()
    {
        var username = $"user-{Guid.NewGuid():N}"[..12];
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(username, "Password123!"));

        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var registered = await registerResponse.Content.ReadFromJsonAsync<LoginResponse>();
        registered.Should().NotBeNull();
        registered!.Token.Should().NotBeNullOrWhiteSpace();

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(username, "Password123!"));
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", registered.Token);
        var listResponse = await _client.GetAsync("/api/products");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_rejects_a_duplicate_username()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest("admin", "Password123!"));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Login_returns_token_for_valid_credentials()
    {
        var payload = await LoginAsync();

        payload.Token.Should().NotBeNullOrWhiteSpace();
        payload.RefreshToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Refresh_returns_a_new_access_token()
    {
        var login = await LoginAsync();

        var response = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(login.RefreshToken));
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var refreshed = await response.Content.ReadFromJsonAsync<LoginResponse>();
        refreshed.Should().NotBeNull();
        refreshed!.Token.Should().NotBeNullOrWhiteSpace();
        refreshed.RefreshToken.Should().NotBe(login.RefreshToken);
    }

    [Fact]
    public async Task Expired_token_is_rejected()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateExpiredToken());

        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Authenticated_user_can_create_and_list_products()
    {
        await AuthenticateAsync();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/products",
            new CreateProductRequest("Travel Mug", "Black", 16.25m, "Keeps drinks warm"));

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be("Travel Mug");

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var listResponse = await _client.GetAsync("/api/products");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await listResponse.Content.ReadFromJsonAsync<PagedProducts>();
        page.Should().NotBeNull();
        page!.Items.Should().Contain(x => x.Id == created.Id);
    }

    [Fact]
    public async Task Colour_filter_returns_matching_products_only()
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync("/api/products?colour=red");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<PagedProducts>();
        page.Should().NotBeNull();
        page!.Items.Should().NotBeEmpty();
        page.Items.Should().OnlyContain(x => x.Colour.Equals("Red", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Search_and_sort_limit_and_order_results()
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync("/api/products?search=shirt&sortBy=price&sortDir=desc");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var page = await response.Content.ReadFromJsonAsync<PagedProducts>();

        page.Should().NotBeNull();
        page!.Items.Should().Contain(x => x.Name.Contains("Shirt", StringComparison.OrdinalIgnoreCase));
        page.Items.Select(x => x.Price).Should().BeInDescendingOrder();
    }

    [Fact]
    public async Task Update_and_delete_require_authentication()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var id = Guid.NewGuid();

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/products/{id}",
            new UpdateProductRequest("Hat", "Red", 10m, null));
        var deleteResponse = await _client.DeleteAsync($"/api/products/{id}");

        updateResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Authenticated_user_can_update_and_delete_a_product()
    {
        await AuthenticateAsync();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/products",
            new CreateProductRequest("Notebook", "Blue", 6.5m, "A5"));
        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        created.Should().NotBeNull();

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/products/{created!.Id}",
            new UpdateProductRequest("Notebook", "Green", 7.25m, "A5 lined"));

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ProductDto>();
        updated.Should().NotBeNull();
        updated!.Colour.Should().Be("Green");
        updated.Price.Should().Be(7.25m);

        var deleteResponse = await _client.DeleteAsync($"/api/products/{created.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Invalid_update_returns_problem_details()
    {
        await AuthenticateAsync();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/products",
            new CreateProductRequest("Cap", "Navy", 9m, null));
        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/products/{created!.Id}",
            new UpdateProductRequest("", "Navy", 9m, null));

        updateResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        updateResponse.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Update_and_delete_return_not_found_for_unknown_product()
    {
        await AuthenticateAsync();
        var id = Guid.NewGuid();

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/products/{id}",
            new UpdateProductRequest("Hat", "Red", 10m, null));
        var deleteResponse = await _client.DeleteAsync($"/api/products/{id}");

        updateResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Paged_list_returns_requested_slice()
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync("/api/products?page=1&pageSize=2");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<PagedProducts>();
        page.Should().NotBeNull();
        page!.Items.Should().HaveCount(2);
        page.Page.Should().Be(1);
        page.PageSize.Should().Be(2);
        page.TotalCount.Should().BeGreaterThan(2);
    }

    private async Task AuthenticateAsync()
    {
        var login = await LoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
    }

    private async Task<LoginResponse> LoginAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin", "Password123!"));
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>();
        payload.Should().NotBeNull();
        return payload!;
    }

    private static string CreateExpiredToken()
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("dev-only-signing-key-change-before-sharing-32"));
        var token = new JwtSecurityToken(
            issuer: "Products.Api",
            audience: "Products.Ui",
            claims: [new Claim(ClaimTypes.Name, "admin")],
            expires: DateTime.UtcNow.AddMinutes(-5),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
