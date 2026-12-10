using DummyJson.Client.Endpoints;
using DummyJson.Client.Http;
using DummyJson.Client.Models.Carts;

namespace DummyJson.Client.Services;

/// <summary>Operations on the /carts resource.</summary>
public sealed class CartsService(ApiClient api)
{
    public Task<ApiResponse<Cart>> AddAsync(AddCartRequest request)
        => api.PostAsync<Cart>(ApiRoutes.Carts.Add, request);

    public Task<ApiResponse<CartsPage>> GetByUserAsync(int userId)
        => api.GetAsync<CartsPage>(ApiRoutes.Carts.ByUser(userId));

    public Task<ApiResponse<Cart>> DeleteAsync(int id)
        => api.DeleteAsync<Cart>(ApiRoutes.Carts.ById(id));
}
