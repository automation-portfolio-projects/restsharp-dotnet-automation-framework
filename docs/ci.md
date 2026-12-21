# GitHub Actions and local validation

[PR validation](../.github/workflows/pr-validation.yml) runs on pull requests targeting main or develop and pushes to either branch. [Manual test execution](../.github/workflows/test-execution.yml) accepts All, Smoke, Regression or Users.

Both call the [reusable runner](../.github/workflows/reusable-test-runner.yml) on Ubuntu. It checks the gate logic, restores the solution, builds Release and runs the selected fixture tests. No credentials or browser setup are required. The workflow publishes test results only. There is no deployment target.

## Reproduce a run locally

Run from the repository root with PowerShell 7 and the .NET 10 SDK. Leave REQRES_LIVE unset.

```sh
pwsh -File scripts/ci/Test-QualityGate.ps1
dotnet restore Gideon.Automation.RestSharp.slnx
dotnet build Gideon.Automation.RestSharp.slnx -c Release --no-restore
pwsh -File scripts/ci/Run-Tests.ps1 -Category All
pwsh -File scripts/ci/Get-TestSummary.ps1 -ReportPath artifacts/test-results/api.trx
```

The runner excludes scenarios tagged External from every category. It removes the previous report before testing. A missing report, zero executed tests, skipped cases or any unsuccessful result fails validation.

## Diagnose failures

- **Missing report** — check restore, build and test discovery first. The summary runs even when an earlier step fails.
- **No tests matched** — check the feature tags and rebuild Release after modifying Gherkin. The script uses the existing build.
- **Unexpected 404 locally** — compare the request method, path and query with UsersHandler.
- **Assertion mismatch** — compare the fixture and expected data with the intended contract before changing either.

GitHub displays the summary on the run page and retains the test-results artifact for 14 days. Download the TRX for individual failures. Local runs overwrite the default report. Use `-ResultsDirectory` to keep separate runs.
