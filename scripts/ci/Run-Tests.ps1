[CmdletBinding()]
param(
    [ValidateSet('All', 'Smoke', 'Regression', 'Users')]
    [string] $Category = 'All',

    [string] $ResultsDirectory = 'artifacts/test-results'
)

$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$project = Join-Path $repoRoot 'tests/Gideon.Automation.RestSharp.Tests/Gideon.Automation.RestSharp.Tests.csproj'
$ResultsDirectory = [System.IO.Path]::GetFullPath($ResultsDirectory, $repoRoot)
New-Item -ItemType Directory -Path $ResultsDirectory -Force | Out-Null

$filter = if ($Category -eq 'All') {
    'Category!=External'
} else {
    "(Category=$Category)&(Category!=External)"
}

$reportPath = Join-Path $ResultsDirectory 'api.trx'
if (Test-Path -LiteralPath $reportPath) {
    Remove-Item -LiteralPath $reportPath
}

Write-Host "Executing category: $Category (filter: $filter)"
& dotnet test $project --configuration Release --no-build --no-restore --filter $filter --logger 'trx;LogFileName=api.trx' --results-directory $ResultsDirectory
$testExitCode = $LASTEXITCODE
if ($testExitCode -ne 0) {
    throw "dotnet test failed with exit code $testExitCode."
}

& (Join-Path $PSScriptRoot 'Assert-TestResults.ps1') -ReportPath $reportPath
