using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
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
    }

    [Fact]
    public async Task Product_list_requires_authentication()
    {
        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Create_product_requires_authentication()
    {
        var response = await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("Hat", "Red", 10m, null));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_returns_token_for_valid_credentials()
    {
        var token = await LoginAsync();

        token.Should().NotBeNullOrWhiteSpace();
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

        var listResponse = await _client.GetAsync("/api/products");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await listResponse.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().Contain(x => x.Id == created.Id);
    }

    [Fact]
    public async Task Colour_filter_returns_matching_products_only()
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync("/api/products?colour=red");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products!.Should().NotBeEmpty();
        products.Should().OnlyContain(x => x.Colour.Equals("Red", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Paged_list_returns_headers_and_requested_slice()
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync("/api/products?page=1&pageSize=2");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().HaveCount(2);
        response.Headers.GetValues("X-Page").Should().ContainSingle("1");
        response.Headers.GetValues("X-Page-Size").Should().ContainSingle("2");
        response.Headers.Contains("X-Total-Count").Should().BeTrue();
    }

    private async Task AuthenticateAsync()
    {
        var token = await LoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task<string> LoginAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin", "Password123!"));
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>();
        payload.Should().NotBeNull();
        return payload!.Token;
    }
}
