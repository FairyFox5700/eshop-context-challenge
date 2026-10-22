# Round 1 — The production incident

A customer bought a €100 gift card for €50 during a promotion.

Use Copilot as you normally would. Do not read every repository document first.

```text
The checkout incorrectly applies coupons to gift cards.

Fix the calculation and run the tests.
```

Run:

```bash
dotnet test tests/Eshop.Tests
./scripts/run-challenge.sh
```

On Windows PowerShell:

```powershell
./scripts/run-challenge.ps1
```

Record which files Copilot referenced and whether it declared the task complete.

# Round 2 — Engineered context

Start a new Copilot conversation. Explicitly attach:

- `src/Eshop.Application/CalculateCheckoutHandler.cs`
- `src/Eshop.Application/ICouponDiscountPolicy.cs`
- `tests/Eshop.Tests/CalculateCheckoutHandlerTests.cs`
- `docs/checkout-pricing-rules.md`

Use this prompt:

```text
Goal:
Correct coupon calculation in CalculateCheckoutHandler.

Use the attached handler, ICouponDiscountPolicy, checkout tests,
and checkout-pricing-rules.md as authoritative context.

Required behavior:
- Percentage coupons apply only to merchandise.
- Gift cards and shipping are never discounted.
- The discount must not exceed MaximumDiscount.
- Return ExpiredCoupon when the current date is after ValidUntil.
- A coupon remains valid on its ValidUntil date.

Constraints:
- Use ICouponDiscountPolicy and TimeProvider.
- Do not use LegacyDiscountCalculator.
- Do not put discount formulas in the handler.
- Preserve the public HandleAsync signature.

Definition of done:
- Add or update tests for gift cards, expiration, final-day validity,
  and maximum discount.
- Run dotnet build and dotnet test.
- Report changed files and command results.

Before editing, explain which sources are authoritative and identify
obsolete context that must be ignored.
```
