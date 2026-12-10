using DummyJson.Client.Http;
using DummyJson.Client.Models.Products;

namespace DummyJson.ApiTests.Contexts;

/// <summary>State for the Products feature within one scenario.</summary>
public sealed class ProductsContext
{
    public ApiResponse<ProductsPage>? SearchResponse { get; set; }

    public ApiResponse<ProductsPage>? PageResponse { get; set; }

    public Product? StoredProduct { get; set; }

    public UpdateProductRequest? UpdateRequest { get; set; }

    public ApiResponse<Product>? UpdateResponse { get; set; }
}
