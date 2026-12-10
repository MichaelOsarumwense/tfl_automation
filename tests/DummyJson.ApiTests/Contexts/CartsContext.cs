using DummyJson.Client.Http;
using DummyJson.Client.Models.Carts;
using DummyJson.Client.Models.Products;

namespace DummyJson.ApiTests.Contexts;

/// <summary>State for the Carts feature within one scenario.</summary>
public sealed class CartsContext
{
    /// <summary>Products fetched from the catalogue before adding them to a cart, keyed by id.</summary>
    public Dictionary<int, Product> CatalogueProducts { get; } = [];

    /// <summary>Items (product id and quantity) to put in the cart, in table order.</summary>
    public List<CartItemRequest> Items { get; } = [];

    public ApiResponse<Cart>? AddResponse { get; set; }

    public Cart? SelectedCart { get; set; }

    public ApiResponse<Cart>? DeleteResponse { get; set; }
}
