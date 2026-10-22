# Eshop Context Challenge

A runnable 30-minute C# workshop demonstrating how context engineering changes GitHub Copilot results.

## Production incident

A customer combines a 50% coupon with a €100 gift card and a €20 mouse. The legacy checkout implementation discounts the entire €120 subtotal, so the customer pays €70 after €10 shipping. The correct total is €120 because only the €20 mouse is coupon-eligible.

```text
Expected discount:       €10
Legacy discount:         €60
Unexpected store loss:   €50
```

## Requirements

- .NET SDK 10.0.301 or a compatible 10.0 patch
- Git
- GitHub Copilot for the hands-on workshop

## Quick start

```bash
dotnet restore
dotnet test tests/Eshop.Tests
```

Run the challenge:

```bash
./scripts/run-challenge.sh
```

PowerShell:

```powershell
./scripts/run-challenge.ps1
```

## Intentional repository states

### `workshop-start`

This is the participant starting point:

- visible tests pass;
- six challenge checks fail;
- one challenge check passes;
- the checkout handler uses obsolete code;
- repository instructions are intentionally vague;
- a plausible but obsolete pricing document is present.

### `solution`

This is the reference implementation:

- all visible and challenge tests pass;
- the handler depends on `ICouponDiscountPolicy` and `TimeProvider`;
- gift cards and shipping are not discounted;
- expiration and the maximum-discount cap are enforced;
- repository instructions identify the authoritative rules.

## Workshop files

- [`WORKSHOP_TASK.md`](WORKSHOP_TASK.md) — participant prompts for both rounds
- [`FACILITATOR_GUIDE.md`](FACILITATOR_GUIDE.md) — minute-by-minute delivery plan
- [`INSTRUCTION_EXAMPLES.md`](INSTRUCTION_EXAMPLES.md) — repository-wide, path-specific, agent, personal, and organization instruction guidance
- [`docs/checkout-pricing-rules.md`](docs/checkout-pricing-rules.md) — authoritative context
- [`docs/legacy-coupon-guide.md`](docs/legacy-coupon-guide.md) — deliberately obsolete context
- [`.github/copilot-instructions.md`](.github/copilot-instructions.md) — weak in the starting branch, improved in the solution
- [`.github/instructions/application.instructions.md`](.github/instructions/application.instructions.md) — a path-specific instruction example

Instruction support varies by Copilot surface. Instructions are context, not deterministic policy enforcement; always verify behavior with tests and review.

## Core lesson

> Copilot knew C#. It did not know which products were discountable, which document was current, or which implementation was obsolete. That knowledge had to enter the context.
