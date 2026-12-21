# How a Users scenario runs

For page 2, Reqnroll substitutes the example values in [Users.feature](../tests/Gideon.Automation.RestSharp.Tests/Features/Users.feature). The binding asks for a typed response, checks all six records against Page2Preset and verifies the count.

| Project | Responsibility |
| --- | --- |
| Tests | Gherkin, step bindings, scenario state, assertions and JSON fixtures |
| Bootstrap | Autofac registrations, destination and fixture or live transport |
| TestData | Expected users and page presets. Bogus is available for generated inputs. |
| Domain | UsersSteps selects a raw response or typed model. UsersApiClient builds the GET request. |
| Model.Domain | Endpoint interfaces, UsersResponseModel and User |
| Platform | Request helpers, RestSharp execution and JSON conversion |
| Model.Platform | ClientRequest, ClientResponse and transport interfaces |

## Scenario isolation

[ScenarioDependencies](../tests/Gideon.Automation.RestSharp.Tests/Hooks/TestDependencies.cs) registers the bindings and calls [Bootstrapper](../tests/Gideon.Automation.RestSharp.Bootstrap/Bootstrapper.cs). The RestSharp client lives in the scenario scope. Response fields belong to each binding instance. Treat the shared expected records as read-only.

In fixture mode, [UsersHandler](../tests/Gideon.Automation.RestSharp.Bootstrap/UsersHandler.cs) matches the method and exact path with query. Unknown requests return 404. The handler reads [JSON](../tests/Gideon.Automation.RestSharp.Tests/Fixtures) separately from the [expected records](../tests/Gideon.Automation.RestSharp.TestData/UsersDataStorage.cs). This tests client behavior but cannot detect changes on a remote server.

Use the raw response for negative tests, status codes and headers exposed by the wrapper. Typed conversion expects a 2xx response by default. Transport failures without an HTTP status raise an exception.

## Add another endpoint

1. Define the response model and client interface in Model.Domain. Map wire names explicitly when JSON differs from C#.
2. Implement the endpoint in Domain using ApiClientBase. Put reusable operations in a steps class.
3. Register both interfaces in Bootstrapper. For offline checks, add a route and fixture with independent expectations in TestData.
4. Add a feature and bindings in Tests. Assert the status and relevant fields. Include a failure case where appropriate.
5. Run the full gate. Use existing tags or update both the manual workflow and the runner's category list for a new selectable category.

For write scenarios, keep created IDs in scenario scope and clean up records in the target test environment. The current demo covers GET only.
