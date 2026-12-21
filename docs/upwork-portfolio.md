# API test automation with RestSharp and .NET 10

I built a C# framework that checks a paginated Users API. Six executable examples cover HTTP status, JSON content, user details, pagination and an empty result set.

Reqnroll scenarios describe the behavior. RestSharp handles requests, Autofac isolates the client per scenario, and FluentAssertions compares the response with expected records.

The default suite runs against local JSON fixtures so contributors can reproduce failures without service credentials. An opt-in live mode sends the same requests to ReqRes. GitHub Actions runs the fixture suite on pull requests and publishes a summary and downloadable TRX report.

[View the scenarios](../tests/Gideon.Automation.RestSharp.Tests/Features/Users.feature) · [Run the project](../README.md) · [Explore the architecture](architecture.md)
