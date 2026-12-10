using System.Text.Json.Serialization;

namespace DummyJson.Client.Models.Carts;

/// <summary>POST /carts/add request.</summary>
public sealed record AddCartRequest(int UserId, IReadOnlyList<CartItemRequest> Products);

public sealed record CartItemRequest(int Id, int Quantity);

/// <summary>A cart. <see cref="IsDeleted"/> and <see cref="DeletedOn"/> are only present on DELETE responses.</summary>
public sealed record Cart(
    int Id,
    IReadOnlyList<CartProduct> Products,
    decimal Total,
    decimal DiscountedTotal,
    int UserId,
    int TotalProducts,
    int TotalQuantity,
    bool? IsDeleted = null,
    DateTimeOffset? DeletedOn = null);

/// <summary>
/// A line in a cart. DummyJSON names the discounted line total <c>discountedPrice</c> on
/// POST /carts/add but <c>discountedTotal</c> on GET /carts; both are mapped here.
/// </summary>
public sealed record CartProduct(
    int Id,
    string Title,
    decimal Price,
    int Quantity,
    decimal Total,
    decimal DiscountPercentage,
    decimal? DiscountedPrice = null,
    decimal? DiscountedTotal = null)
{
    [JsonIgnore]
    public decimal? LineDiscountedTotal => DiscountedTotal ?? DiscountedPrice;
}

public sealed record CartsPage(IReadOnlyList<Cart> Carts);
