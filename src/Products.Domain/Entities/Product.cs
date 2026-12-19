namespace Products.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Colour { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Product()
    {
    }

    // Keep invariants on the entity so invalid products never reach persistence.
    public static Product Create(string name, string colour, decimal price, string? description)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow
        };

        product.Update(name, colour, price, description);
        return product;
    }

    public void Update(string name, string colour, decimal price, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(colour))
        {
            throw new ArgumentException("Colour is required.", nameof(colour));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be greater than zero.");
        }

        Name = name.Trim();
        Colour = colour.Trim();
        Price = decimal.Round(price, 2);
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
