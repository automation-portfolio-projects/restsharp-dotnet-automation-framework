# RestSharp .NET API automation framework

This .NET 10 solution runs Gherkin scenarios with Reqnroll and xUnit. RestSharp sends requests, Autofac creates the scenario dependencies, and FluentAssertions checks raw responses and typed models.

**The default run uses local JSON fixtures.** It exercises request construction, routing, parsing and assertions without contacting ReqRes. Use live mode to check the service itself.

[Architecture](docs/architecture.md) · [CI and troubleshooting](docs/ci.md) · [Solution](Gideon.Automation.RestSharp.slnx)

## Run the suite

Install the .NET 10 SDK and run these commands from the repository root. The first restore needs access to NuGet or a populated package cache.

```sh
dotnet restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
```

The [Users feature](tests/Gideon.Automation.RestSharp.Tests/Features/Users.feature) expands to six cases.

| Request | Checks |
| --- | --- |
| GET /api/users?page=1 | HTTP 200, JSON content type, nonempty body and page number |
| GET /api/users?page=1 and page=2 | Six users per page and expected user details for each page |
| GET /api/users?page=2 | Byron Fields appears with the expected details |
| GET /api/users?page=100 | Empty user list |

For the same validation as CI, use PowerShell 7 after the Release build.

```sh
pwsh -File scripts/ci/Run-Tests.ps1 -Category All
```

Choose `Smoke` for the HTTP response check. Both `Users` and `Regression` currently select all six cases. See the [TRX report](docs/ci.md) for failure details.

## Check the live API

Review [env.demo.json](tests/Gideon.Automation.RestSharp.Tests/env.demo.json) before enabling live requests. The default destination is https://reqres.in/. Supply `REQRES_API_KEY` through your environment if needed. The client forwards it as `x-api-key` only in live mode. Keep credentials out of JSON, source control and reports.

```powershell
$env:REQRES_LIVE = '1'
try {
    pwsh -File scripts/ci/Run-Tests.ps1 -Category Smoke
} finally {
    Remove-Item Env:REQRES_LIVE
}
```

Live results depend on service availability, access and data. The full suite assumes the same users and pagination as the fixtures. Changing the base URL alone does not adapt those expectations to a different API.
