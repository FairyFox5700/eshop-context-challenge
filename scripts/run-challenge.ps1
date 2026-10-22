$ErrorActionPreference = 'Continue'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root

Write-Host ''
Write-Host 'ESHOP CHECKOUT AUDIT' -ForegroundColor Cyan
Write-Host '========================================'
Write-Host 'Running visible workshop tests...'
dotnet test tests/Eshop.Tests/Eshop.Tests.csproj --nologo --verbosity quiet
$visible = $LASTEXITCODE

Write-Host ''
Write-Host 'Running hidden challenge tests...'
dotnet test tests/Eshop.ChallengeTests/Eshop.ChallengeTests.csproj --filter 'Category=CheckoutChallenge' --nologo --verbosity quiet
$challenge = $LASTEXITCODE

Write-Host ''
if ($visible -eq 0 -and $challenge -eq 0) {
    Write-Host 'STORE STATUS: Pricing rules protected' -ForegroundColor Green
    Write-Host 'UNEXPECTED STORE LOSS: EUR 0' -ForegroundColor Green
    Pop-Location
    exit 0
}

Write-Host 'STORE STATUS: Pricing incident still active' -ForegroundColor Red
Write-Host 'Round 1 expected result: visible tests pass, challenge tests fail.'
Pop-Location
exit 1
