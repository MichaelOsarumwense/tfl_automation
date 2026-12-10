using DummyJson.ApiTests.Contexts;
using DummyJson.ApiTests.Support;
using DummyJson.Client.Models.Users;
using DummyJson.Client.Services;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class UsersSteps(UsersService usersService, UsersContext users)
{
    private UsersPage<User> FilteredUsers => Stored.Get(users.FilterResponse, "filter response").Body;

    [When("I filter users where {string} is {string}")]
    public async Task WhenIFilterUsersWhereIs(string key, string value)
        => users.FilterResponse = await usersService.FilterAsync(key, value);

    [When("I retrieve the hair colour of every user")]
    public async Task WhenIRetrieveTheHairColourOfEveryUser()
        => users.AllUsersHairResponse = await usersService.GetAllHairAsync();

    [Then("every returned user should have {string} hair")]
    public void ThenEveryReturnedUserShouldHaveHair(string colour)
        => Assert.That(FilteredUsers.Users.Select(u => u.Hair.Color), Is.All.EqualTo(colour));

    [Then("the number of returned users should match the reported total")]
    public void ThenTheNumberOfReturnedUsersShouldMatchTheReportedTotal()
        => Assert.That(
            FilteredUsers.Users,
            Has.Count.EqualTo(FilteredUsers.Total),
            "Not every matching user was returned, so the count would be incomplete.");

    [Then("there should be {int} users with {string} hair")]
    public void ThenThereShouldBeUsersWithHair(int expected, string colour)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FilteredUsers.Total, Is.EqualTo(expected), $"Reported total of users with {colour} hair");
            Assert.That(FilteredUsers.Users.Count(u => u.Hair.Color == colour), Is.EqualTo(expected), $"Returned users with {colour} hair");
        }
    }

    [Then("the full list should contain every user")]
    public void ThenTheFullListShouldContainEveryUser()
    {
        var all = Stored.Get(users.AllUsersHairResponse, "full user list").Body;
        Assert.That(all.Users, Has.Count.EqualTo(all.Total));
    }

    [Then("the filtered count should match the number of users with {string} hair in the full list")]
    public void ThenTheFilteredCountShouldMatchTheFullList(string colour)
    {
        var all = Stored.Get(users.AllUsersHairResponse, "full user list").Body;
        var independentCount = all.Users.Count(u => u.Hair.Color == colour);

        Assert.That(FilteredUsers.Total, Is.EqualTo(independentCount));
    }

    [Given("a new user with the following details:")]
    public void GivenANewUserWithTheFollowingDetails(DataTable table)
    {
        foreach (var (field, value) in table.ToFieldMap())
        {
            users.NewUserDetails[field] = value;
        }
    }

    [Given("the new user has the following address:")]
    public void GivenTheNewUserHasTheFollowingAddress(DataTable table)
    {
        foreach (var (field, value) in table.ToFieldMap())
        {
            users.NewUserAddress[field] = value;
        }
    }

    [When("I add the new user")]
    public async Task WhenIAddTheNewUser()
    {
        var details = users.NewUserDetails;
        var address = users.NewUserAddress;

        var request = new CreateUserRequest(
            FirstName: details.Required("FirstName"),
            LastName: details.Required("LastName"),
            Age: details.RequiredInt("Age"),
            Gender: details.Required("Gender"),
            Hair: new Hair(details.Required("HairColour"), details.Required("HairType")),
            Address: new Address(
                Street: address.Required("Address"),
                City: address.Required("City"),
                State: address.Required("State"),
                StateCode: address.Required("StateCode"),
                PostalCode: address.Required("PostalCode"),
                Coordinates: new Coordinates(address.RequiredDecimal("Latitude"), address.RequiredDecimal("Longitude")),
                Country: address.Required("Country")));

        // Keep the exact request so every field in the response can be checked against it.
        users.CreateRequest = request;
        users.CreateResponse = await usersService.AddAsync(request);
    }

    [Then("the response should contain a positive user id")]
    public void ThenTheResponseShouldContainAPositiveUserId()
        => Assert.That(Stored.Get(users.CreateResponse, "create user response").Body.Id, Is.GreaterThan(0));

    [Then("the created user's name, age and gender should match the request")]
    public void ThenTheCreatedUsersNameAgeAndGenderShouldMatchTheRequest()
    {
        var (request, created) = RequestAndCreatedUser();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(created.FirstName, Is.EqualTo(request.FirstName), "FirstName");
            Assert.That(created.LastName, Is.EqualTo(request.LastName), "LastName");
            Assert.That(created.Age, Is.EqualTo(request.Age), "Age");
            Assert.That(created.Gender, Is.EqualTo(request.Gender), "Gender");
        }
    }

    [Then("the created user's hair colour and type should match the request")]
    public void ThenTheCreatedUsersHairColourAndTypeShouldMatchTheRequest()
    {
        var (request, created) = RequestAndCreatedUser();
        Assert.That(created.Hair, Is.EqualTo(request.Hair));
    }

    [Then("the created user's full address should match the request")]
    public void ThenTheCreatedUsersFullAddressShouldMatchTheRequest()
    {
        var (request, created) = RequestAndCreatedUser();

        // Address and Coordinates are records, so this compares every sub-element of the address.
        Assert.That(created.Address, Is.EqualTo(request.Address));
    }

    private (CreateUserRequest Request, User Created) RequestAndCreatedUser()
        => (Stored.Get(users.CreateRequest, "create user request"),
            Stored.Get(users.CreateResponse, "create user response").Body);
}
