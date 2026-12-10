namespace DummyJson.Client.Models.Products;

/// <summary>
/// A DummyJSON product (scalar fields only, so record equality compares every modelled field).
/// <see cref="Sku"/> is nullable because PUT /products/{id} returns only a subset of fields.
/// </summary>
public sealed record Product(
    int Id,
    string Title,
    string Description,
    string Category,
    decimal Price,
    decimal DiscountPercentage,
    decimal Rating,
    int Stock,
    string? Brand,
    string? Sku);

/// <summary>A page of products, as returned by GET /products and GET /products/search.</summary>
public sealed record ProductsPage(IReadOnlyList<Product> Products, int Total, int Skip, int Limit);

/// <summary>PUT /products/{id} request. Only the title is sent.</summary>
public sealed record UpdateProductRequest(string Title);
