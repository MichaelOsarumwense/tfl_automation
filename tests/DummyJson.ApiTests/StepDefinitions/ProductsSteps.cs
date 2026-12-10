using DummyJson.ApiTests.Contexts;
using DummyJson.ApiTests.Support;
using DummyJson.Client.Models.Products;
using DummyJson.Client.Services;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class ProductsSteps(ProductsService productsService, ProductsContext products)
{
    private ProductsPage SearchResults => Stored.Get(products.SearchResponse, "search response").Body;

    private ProductsPage Page => Stored.Get(products.PageResponse, "paginated response").Body;

    private Product StoredProduct => Stored.Get(products.StoredProduct, "product");

    [Given("I have retrieved product {int}")]
    public async Task GivenIHaveRetrievedProduct(int id)
    {
        var response = await productsService.GetByIdAsync(id);
        Assert.That(response.StatusCode, Is.EqualTo(200), $"Precondition failed: product {id} could not be retrieved.");

        var product = response.Body;
        Assert.That(product.Id, Is.EqualTo(id), "The lookup returned a different product ID.");
        products.StoredProduct = product;
    }

    [When("I search for products matching {string}")]
    public async Task WhenISearchForProductsMatching(string query)
        => products.SearchResponse = await productsService.SearchAsync(query);

    [When("I request product number {int} from the product list using pagination")]
    public async Task WhenIRequestProductNumberFromTheProductListUsingPagination(int position)
    {
        // A page size of 1 makes the page number equal to the product's position,
        // so the response contains only the requested product.
        const int pageSize = 1;
        products.PageResponse = await productsService.GetPageAsync(limit: pageSize, skip: position - 1);
    }

    [When("I update the title of the stored product to {string}")]
    public async Task WhenIUpdateTheTitleOfTheStoredProductTo(string title)
    {
        products.UpdateRequest = new UpdateProductRequest(Title: title);
        products.UpdateResponse = await productsService.UpdateAsync(StoredProduct.Id, products.UpdateRequest);
    }

    [Then("the search results should include exactly one product titled {string}")]
    public void ThenTheSearchResultsShouldIncludeExactlyOneProductTitled(string title)
        => Assert.That(
            SearchResults.Products.Count(p => p.Title == title),
            Is.EqualTo(1),
            $"Titles returned: {string.Join(", ", SearchResults.Products.Select(p => p.Title))}");

    [Then("the price of the product titled {string} should be {decimal}")]
    public void ThenThePriceOfTheProductTitledShouldBe(string title, decimal price)
        => Assert.That(FindInSearchResults(title).Price, Is.EqualTo(price));

    [Then("the page should contain exactly {int} product(s)")]
    public void ThenThePageShouldContainExactlyProducts(int count)
        => Assert.That(Page.Products, Has.Count.EqualTo(count));

    [Then("the page should start at skip {int} with a limit of {int}")]
    public void ThenThePageShouldStartAtSkipWithALimitOf(int skip, int limit)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Page.Skip, Is.EqualTo(skip), "skip");
            Assert.That(Page.Limit, Is.EqualTo(limit), "limit");
            Assert.That(Page.Total, Is.GreaterThan(skip), "total");
        }
    }

    [Then("the product on the page should have the following details:")]
    public void ThenTheProductOnThePageShouldHaveTheFollowingDetails(DataTable table)
    {
        var expected = table.Rows.Single();
        var product = Page.Products.Single();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(product.Id, Is.EqualTo(expected.GetInt("Id")), "Id");
            Assert.That(product.Title, Is.EqualTo(expected["Title"]), "Title");
            Assert.That(product.Price, Is.EqualTo(expected.GetDecimal("Price")), "Price");
        }
    }

    [Then("the response should contain the updated title for the stored product")]
    public void ThenTheResponseShouldContainTheUpdatedTitleForTheStoredProduct()
    {
        var request = Stored.Get(products.UpdateRequest, "update request");
        var updated = Stored.Get(products.UpdateResponse, "update response").Body;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(request.Title, Is.Not.EqualTo(StoredProduct.Title), "The new title must differ from the original for the test to be meaningful.");
            Assert.That(updated.Id, Is.EqualTo(StoredProduct.Id), "Id");
            Assert.That(updated.Title, Is.EqualTo(request.Title), "Title");
        }
    }

    private Product FindInSearchResults(string title)
        => SearchResults.Products.SingleOrDefault(p => p.Title == title)
            ?? throw new AssertionException($"No single product titled '{title}' was found in the search results.");
}
