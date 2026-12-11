# DummyJSON API tests

Nine Gherkin scenarios exercise the public DummyJSON API. From the directory containing the solution, run the following command with the .NET 10 SDK and internet access.

```sh
dotnet test
```

The expected result is nine passes. To walk through pagination alone, run `dotnet test --filter "Category=scenario-6"`. Feature tags such as `Category=carts` select a resource.

## Exercises

| Scenario | Request | What the test checks |
|---|---|---|
| 1 | POST /auth/login | Successful login stores a JWT whose user ID and username match the login response. |
| 2 | POST /auth/login, GET /auth/me | The stored bearer token retrieves the expected ID and names for Emily Johnson. |
| 3 | GET /users/filter, GET /users | All 25 matches have red hair. Counting independently across the full list confirms the total. |
| 4 | POST /users/add | The response has a positive ID and echoes the submitted personal details, hair, address and coordinates. |
| 5 | GET /products/search | Exactly one result has the title iPhone 13 Pro, priced at 1099.99. |
| 6 | GET /products?limit=1&skip=14 | Skipping 14 returns one product. Its ID, title and price match the expected 15th product. |
| 7 | GET and PUT /products/121 | The requested title differs from the original. The update response identifies product 121 and contains the new title. |
| 8 | POST /auth/login, five catalogue GETs, POST /carts/add | The cart uses the user ID from login and contains the five requested products and quantities. Line rates match the catalogue, their sum is 48.53 and the prices reconcile. |
| 9 | POST /auth/login, GET /carts/user/{userId}, DELETE /carts/{id} | The response identifies the cart selected from the logged-in user's carts, marks it deleted and includes a recent deletion timestamp. |

## Design decisions

- **Reqnroll and NUnit.** Reqnroll keeps the brief's Gherkin readable and binds it to C# steps. NUnit supplies the assertions and lets reviewers run individual scenarios with the .NET test runner.
- **RestSharp and typed records.** RestSharp handles request construction and query encoding. Typed records make nested request and response fields explicit, so assertions can compare values such as an address and its coordinates directly.
- **Separate client and test projects.** `src/DummyJson.Client` contains routes, services and HTTP models. `tests/DummyJson.ApiTests` contains features, bindings, fixtures and diagnostics. A shared connection pool serves the suite. A test-side observer records each scenario's latest exchange for common status checks.
- **Scenario-local request chaining.** The login response supplies the bearer token for `/auth/me` and the owner ID for the cart exercises. Cart deletion uses the ID returned by the owner's cart lookup. Product update uses the ID returned by its precondition GET. Every scenario obtains its own data and can run independently.

DummyJSON simulates writes. Creation, update and deletion checks use the immediate response. The deletion exercise uses a cart found through the logged-in user. The public demo account in `tests/DummyJson.ApiTests/appsettings.json` corresponds to the identity asserted in the auth feature. Fixed prices and counts likewise describe the challenge dataset.

For exercise 8, “total discounted percentage” is interpreted as the sum of the five returned product rates, counted once per distinct product. **48.53 is that sum.** A basket-wide savings rate would weight each line by its value. Monetary checks use catalogue prices and rates, requested quantities (checked separately), and whole-unit rounding for each discounted line, as observed on the add-cart endpoint. The expected cart discount total is the sum of those rounded amounts.

## Configuration

Defaults are in `tests/DummyJson.ApiTests/appsettings.json`. Override settings with the `DUMMYJSON_` prefix and double underscores between sections. Common overrides include `DUMMYJSON_Api__BaseUrl` and `DUMMYJSON_Api__TimeoutSeconds`. If you change the demo account via `DUMMYJSON_Credentials__Username` and `DUMMYJSON_Credentials__Password`, update the expected identity in `Auth.feature` and use an account with an existing cart.

The credentials in `appsettings.json` are DummyJSON's public demo account, published in its documentation, and are committed so the suite runs with no setup. On a real project they would never be committed: they would come from `dotnet user-secrets` locally and from GitHub Actions secrets in CI, passed in through the `DUMMYJSON_Credentials__*` environment variables the suite already reads.

## Walkthrough and diagnostics

Start with [Products.feature](tests/DummyJson.ApiTests/Features/Products.feature), follow the pagination binding in [ProductsSteps.cs](tests/DummyJson.ApiTests/StepDefinitions/ProductsSteps.cs), then inspect the query in [ProductsService.cs](src/DummyJson.Client/Services/ProductsService.cs). The page-size assertion catches extra products. Checking the expected ID, title and price catches the wrong offset.

For request details, run `dotnet test --logger "console;verbosity=detailed"`. The scenario logger masks token and password fields and truncates long bodies. The Reqnroll HTML report is generated below the test project's build output in `TestResults/reqnroll_report.html`.

## AI usage disclaimer

I directed this solution and own every decision in it. I set the requirements and priorities, including that the suite should demonstrate capturing values (tokens and ids) from one response and using them in later requests. I chose the tooling and how to interpret the ambiguous requirements. I reviewed the implementation, cut it back to the nine exercises, commissioned independent reviews, and directed the resulting fixes (anchoring the product id, handling non-JSON errors, upgrading to .NET 10).

I collaborated with Claude (Anthropic) to work through the detailed design and write the code, and used OpenAI Codex to review it. I have read, run and verified everything in this repository and can explain any part of it.
