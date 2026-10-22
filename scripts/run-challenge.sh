#!/usr/bin/env bash
set -u

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

echo
echo '🛍️  ESHOP CHECKOUT AUDIT'
echo '========================================'
echo 'Running visible workshop tests...'
dotnet test tests/Eshop.Tests/Eshop.Tests.csproj --nologo --verbosity quiet
visible=$?

echo
echo 'Running hidden challenge tests...'
dotnet test tests/Eshop.ChallengeTests/Eshop.ChallengeTests.csproj --filter 'Category=CheckoutChallenge' --nologo --verbosity quiet
challenge=$?

echo
if [[ $visible -eq 0 && $challenge -eq 0 ]]; then
  echo 'STORE STATUS: ✅ Pricing rules protected'
  echo 'UNEXPECTED STORE LOSS: €0'
  exit 0
fi

echo 'STORE STATUS: ❌ Pricing incident still active'
echo 'Round 1 expected result: visible tests pass, challenge tests fail.'
exit 1
