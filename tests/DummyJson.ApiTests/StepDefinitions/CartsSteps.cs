using DummyJson.ApiTests.Contexts;
using DummyJson.ApiTests.Support;
using DummyJson.Client.Models.Carts;
using DummyJson.Client.Services;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class CartsSteps(
    CartsService cartsService,
    ProductsService productsService,
    CartsContext carts,
    AuthContext auth)
{
    /// <summary>DummyJSON line and cart totals are floating-point; allow a 1p rounding difference.</summary>
    private const decimal MoneyTolerance = 0.01m;

    private Cart AddedCart => Stored.Get(carts.AddResponse, "add cart response").Body;

    [Given("I have retrieved the following products from the catalogue:")]
    public async Task GivenIHaveRetrievedTheFollowingProductsFromTheCatalogue(DataTable table)
    {
        foreach (var row in table.Rows)
        {
            var id = row.GetInt("ProductId");
            var response = await productsService.GetByIdAsync(id);
            Assert.That(response.StatusCode, Is.EqualTo(200), $"Precondition failed: product {id} could not be retrieved.");

            var product = response.Body;
            Assert.That(product.Id, Is.EqualTo(id), "The catalogue lookup returned a different product ID.");

            // The catalogue values are the independent source for the expected cart values.
            carts.CatalogueProducts[id] = product;
            carts.Items.Add(new CartItemRequest(id, row.GetInt("Quantity")));
        }
    }

    [Given("I have found an existing cart for the logged-in user")]
    public async Task GivenIHaveFoundACartForTheLoggedInUser()
    {
        var userId = auth.RequireLoggedInUser().Id;
        var response = await cartsService.GetByUserAsync(userId);
        Assert.That(response.StatusCode, Is.EqualTo(200), $"Could not retrieve carts for user {userId}.");

        var userCarts = response.Body.Carts;
        Assert.That(userCarts, Is.Not.Empty, $"Expected an existing cart for user {userId}.");
        Assert.That(userCarts.Select(cart => cart.UserId), Is.All.EqualTo(userId));
        carts.SelectedCart = userCarts[0];
    }

    [When("I add the retrieved products to a new cart for the logged-in user")]
    public async Task WhenIAddTheProductsToACartForTheLoggedInUser()
    {
        var request = new AddCartRequest(auth.RequireLoggedInUser().Id, [.. carts.Items]);
        carts.AddResponse = await cartsService.AddAsync(request);
    }

    [When("I delete the selected cart")]
    public async Task WhenIDeleteTheSelectedCart()
    {
        var selected = Stored.Get(carts.SelectedCart, "selected cart");
        carts.DeleteResponse = await cartsService.DeleteAsync(selected.Id);
    }

    [Then("the cart should belong to the logged-in user")]
    public void ThenTheCartShouldBelongToTheLoggedInUser()
        => Assert.That(AddedCart.UserId, Is.EqualTo(auth.RequireLoggedInUser().Id));

    [Then("the cart should contain {int} products with a total quantity of {int}")]
    public void ThenTheCartShouldContainProductsWithATotalQuantityOf(int productCount, int totalQuantity)
    {
        var cart = AddedCart;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(cart.Products, Has.Count.EqualTo(productCount), "products");
            Assert.That(cart.TotalProducts, Is.EqualTo(productCount), "totalProducts");
            Assert.That(cart.TotalQuantity, Is.EqualTo(totalQuantity), "totalQuantity");
            Assert.That(
                cart.Products.Select(p => (p.Id, p.Quantity)),
                Is.EquivalentTo(carts.Items.Select(i => (i.Id, i.Quantity))),
                "The cart's products and quantities should be exactly those requested.");
        }
    }

    [Then("each cart product's discount percentage should match the catalogue")]
    public void ThenEachCartProductsDiscountPercentageShouldMatchTheCatalogue()
    {
        using (Assert.EnterMultipleScope())
        {
            foreach (var line in AddedCart.Products)
            {
                Assert.That(
                    line.DiscountPercentage,
                    Is.EqualTo(carts.CatalogueProducts[line.Id].DiscountPercentage),
                    $"discountPercentage of product {line.Id}");
            }
        }
    }

    [Then("the sum of the five line discount percentages should be {decimal}")]
    public void ThenTheSumOfLineDiscountPercentagesShouldBe(decimal expected)
        => Assert.That(AddedCart.Products.Sum(line => line.DiscountPercentage), Is.EqualTo(expected));

    [Then("the cart's price totals should be consistent with its products")]
    public void ThenTheCartsPriceTotalsShouldBeConsistentWithItsProducts()
    {
        var cart = AddedCart;

        using (Assert.EnterMultipleScope())
        {
            decimal expectedCartDiscountedTotal = 0;
            foreach (var line in cart.Products)
            {
                var product = carts.CatalogueProducts[line.Id];
                var lineTotal = product.Price * line.Quantity;
                // POST /carts/add returns each discounted line amount rounded to a whole unit.
                var discounted = decimal.Round(lineTotal * (1 - product.DiscountPercentage / 100), MidpointRounding.AwayFromZero);
                expectedCartDiscountedTotal += discounted;
                Assert.That(line.LineDiscountedTotal, Is.EqualTo(discounted), $"discounted amount of product {line.Id}");
                Assert.That(line.Price, Is.EqualTo(product.Price), $"price of product {line.Id}");
                Assert.That(line.Total, Is.EqualTo(lineTotal).Within(MoneyTolerance), $"total of product {line.Id}");
            }

            Assert.That(cart.Total, Is.EqualTo(cart.Products.Sum(p => p.Total)).Within(MoneyTolerance), "cart total");
            Assert.That(cart.DiscountedTotal, Is.EqualTo(expectedCartDiscountedTotal), "cart discountedTotal");
            Assert.That(cart.DiscountedTotal, Is.LessThan(cart.Total), "discountedTotal should be less than total");
        }
    }

    [Then("the response should confirm the selected cart was deleted")]
    public void ThenTheResponseShouldConfirmTheSelectedCartWasDeleted()
    {
        var selected = Stored.Get(carts.SelectedCart, "selected cart");
        var deleted = Stored.Get(carts.DeleteResponse, "delete cart response").Body;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(deleted.Id, Is.EqualTo(selected.Id), "id");
            Assert.That(deleted.UserId, Is.EqualTo(selected.UserId), "userId");
            Assert.That(deleted.IsDeleted, Is.True, "isDeleted");
            Assert.That(deleted.DeletedOn, Is.EqualTo(DateTimeOffset.UtcNow).Within(TimeSpan.FromMinutes(5)), "deletedOn");
        }
    }
}
