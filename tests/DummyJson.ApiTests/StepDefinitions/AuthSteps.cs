using System.Text.Json;
using DummyJson.ApiTests.Contexts;
using DummyJson.ApiTests.Support;
using DummyJson.Client.Models.Auth;
using DummyJson.Client.Services;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class AuthSteps(AuthService authService, AuthContext auth, TestSettings settings)
{
    private CredentialsSettings Credentials => settings.Credentials;

    [Given("I am logged in with valid credentials")]
    public async Task GivenIAmLoggedInWithValidCredentials()
    {
        await LogInAsync(Credentials.Username, Credentials.Password);
        Assert.That(
            auth.LoginResponse!.StatusCode,
            Is.EqualTo(200),
            "Precondition failed: could not log in with the configured credentials.");
    }

    [When("I log in with valid credentials")]
    public Task WhenILogInWithValidCredentials() => LogInAsync(Credentials.Username, Credentials.Password);

    [When("I request the current user with the stored access token")]
    public async Task WhenIRequestTheCurrentUserWithTheStoredAccessToken()
        => auth.CurrentUserResponse = await authService.GetCurrentUserAsync(auth.RequireAccessToken());

    [Then("the stored access token should identify the logged-in user")]
    public void ThenTheStoredAccessTokenShouldIdentifyTheLoggedInUser()
    {
        var login = auth.RequireLoggedInUser();
        Assert.That(!string.IsNullOrWhiteSpace(auth.AccessToken) && auth.AccessToken == login.AccessToken,
            "Expected the access token from login to be stored.");

        var segments = auth.RequireAccessToken().Split('.');
        Assert.That(segments, Has.Length.EqualTo(3).And.All.Not.Empty, "Expected a signed JWT.");

        using var header = ReadJwtJson(segments[0]);
        using var payload = ReadJwtJson(segments[1]);
        Assert.That(header.RootElement.GetProperty("alg").GetString(), Is.Not.Null.And.Not.Empty.And.Not.EqualTo("none"));
        Assert.That(payload.RootElement.GetProperty("id").GetInt32(), Is.EqualTo(login.Id), "JWT user ID");
        Assert.That(payload.RootElement.GetProperty("username").GetString(), Is.EqualTo(login.Username), "JWT username");
    }

    [Then("the current user's id, first name and last name should match the login response")]
    public void ThenTheCurrentUsersIdFirstNameAndLastNameShouldMatchTheLoginResponse()
    {
        var login = auth.RequireLoggedInUser();
        var currentUser = Stored.Get(auth.CurrentUserResponse, "current user response").Body;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(currentUser.Id, Is.EqualTo(login.Id), "Id");
            Assert.That(currentUser.FirstName, Is.EqualTo(login.FirstName), "FirstName");
            Assert.That(currentUser.LastName, Is.EqualTo(login.LastName), "LastName");
        }
    }

    [Then("the current user should be:")]
    public void ThenTheCurrentUserShouldBe(DataTable table)
    {
        var expected = table.ToFieldMap();
        var currentUser = Stored.Get(auth.CurrentUserResponse, "current user response").Body;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(currentUser.Id, Is.EqualTo(expected.RequiredInt("Id")), "Id");
            Assert.That(currentUser.FirstName, Is.EqualTo(expected.Required("FirstName")), "FirstName");
            Assert.That(currentUser.LastName, Is.EqualTo(expected.Required("LastName")), "LastName");
        }
    }

    private async Task LogInAsync(string username, string password)
    {
        var response = await authService.LoginAsync(
            new LoginRequest(username, password, Credentials.TokenExpiryMinutes));
        auth.LoginResponse = response;

        // Keep the token for this scenario.
        if (response.IsSuccess)
        {
            auth.AccessToken = response.Body.AccessToken;
        }
    }

    private static JsonDocument ReadJwtJson(string segment)
    {
        var base64 = segment.Replace('-', '+').Replace('_', '/');
        return JsonDocument.Parse(Convert.FromBase64String(base64.PadRight((base64.Length + 3) / 4 * 4, '=')));
    }
}
