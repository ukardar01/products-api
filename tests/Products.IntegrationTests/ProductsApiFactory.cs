using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Products.IntegrationTests;

public sealed class ProductsApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"products-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        // Minimal hosting reads Jwt:Key while the app is building, so these values
        // have to be set on the host rather than only in ConfigureAppConfiguration.
        builder.UseSetting("ConnectionStrings:Products", $"Data Source={_dbPath};Pooling=False");
        builder.UseSetting("Database:Provider", "Sqlite");
        builder.UseSetting("Jwt:Key", "dev-only-signing-key-change-before-sharing-32");
        builder.UseSetting("Jwt:Issuer", "Products.Api");
        builder.UseSetting("Jwt:Audience", "Products.Ui");
        builder.UseSetting("DemoAuth:Username", "admin");
        builder.UseSetting("DemoAuth:PasswordHash", "100000.gj1i9YVYYpMPMM8p1MD4mg==.EpjGpeiezAMadIcXZ5B10ggtRoIdOis8O+LNN+TGHZI=");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        foreach (var path in new[] { _dbPath, _dbPath + "-shm", _dbPath + "-wal" })
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
