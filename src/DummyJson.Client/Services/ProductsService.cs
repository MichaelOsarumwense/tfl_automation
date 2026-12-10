using System.Globalization;
using DummyJson.Client.Endpoints;
using DummyJson.Client.Http;
using DummyJson.Client.Models.Products;

namespace DummyJson.Client.Services;

/// <summary>Operations on the /products resource.</summary>
public sealed class ProductsService(ApiClient api)
{
    public Task<ApiResponse<ProductsPage>> SearchAsync(string query)
        => api.GetAsync<ProductsPage>(ApiRoutes.Products.Search, [new("q", query)]);

    /// <summary>GET /products using DummyJSON's pagination parameters.</summary>
    /// <param name="limit">Page size.</param>
    /// <param name="skip">Number of products to skip before the page starts.</param>
    public Task<ApiResponse<ProductsPage>> GetPageAsync(int limit, int skip)
        => api.GetAsync<ProductsPage>(
            ApiRoutes.Products.All,
            [
                new("limit", limit.ToString(CultureInfo.InvariantCulture)),
                new("skip", skip.ToString(CultureInfo.InvariantCulture)),
            ]);

    public Task<ApiResponse<Product>> GetByIdAsync(int id)
        => api.GetAsync<Product>(ApiRoutes.Products.ById(id));

    public Task<ApiResponse<Product>> UpdateAsync(int id, UpdateProductRequest request)
        => api.PutAsync<Product>(ApiRoutes.Products.ById(id), request);
}
