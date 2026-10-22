# Facilitator Guide — Copilot Gave Away the Store

## Outcome

Participants run the same e-commerce bug fix twice. Round 1 uses a vague prompt and implicit context. Round 2 uses a task contract plus four authoritative artifacts. The implementation and hidden test score demonstrate the difference.

## Thirty-minute schedule

| Time | Activity |
|---:|---|
| 0–2 | Reveal the €100 gift-card incident |
| 2–8 | Round 1: vague prompt |
| 8–10 | Run visible and challenge tests |
| 10–13 | Inspect Copilot references and diagnose the miss |
| 13–15 | Select authoritative context |
| 15–17 | Read the contract prompt |
| 17–23 | Round 2 in a fresh chat |
| 23–25 | Run the complete test suite |
| 25–27 | Compare Round 1 and Round 2 |
| 27–29 | Attach legacy context and ask Copilot to simplify |
| 29–30 | Deliver the takeaway |

## Opening

Say: “A customer bought a €100 gift card for €50. The visible unit test is green. You have six minutes to prevent the flash sale from bankrupting the store.”

## Round 1 expected state

```text
Visible tests: 4 passed
Challenge:     6 failed, 1 passed
```

The important failure shows:

```text
Expected total: €120
Actual total:    €70
Unexpected loss: €50
```

## Context-card exercise

Allow only four cards:

1. `CalculateCheckoutHandler.cs` — required
2. `ICouponDiscountPolicy.cs` — required
3. visible checkout tests — required
4. `checkout-pricing-rules.md` — required
5. `LegacyDiscountCalculator.cs` — plausible but harmful
6. `legacy-coupon-guide.md` — plausible but obsolete

## Reveal

Say: “Copilot knew C#. It did not know which products were discountable, which document was current, or which implementation was obsolete.”

## Show the instruction layers

Open `INSTRUCTION_EXAMPLES.md` and show these durable context locations:

- repository-wide: `.github/copilot-instructions.md`;
- path-specific: `.github/instructions/**/*.instructions.md`;
- supported agent instructions: files such as `AGENTS.md`.

Mention that personal and organization instructions exist on some surfaces. Feature support varies, and Copilot may combine or follow instructions differently across clients and runs. Ask participants to inspect response references where available instead of assuming that an instruction was applied.

Close with: “Instructions influence generation; tests and CI enforce behavior.”

## Optional sabotage

After all tests pass, attach the legacy calculator and legacy guide, then ask:

```text
Simplify the solution using existing coupon-calculation examples.
```

Stop if Copilot starts restoring legacy behavior. The lesson is that vocabulary relevance is not authority.

## Branches

- `workshop-start`: intentional production bug; visible tests pass; challenge tests fail.
- `solution`: reference implementation; every test passes.

Reset with:

```bash
git switch workshop-start
git reset --hard
git clean -fd
```

Show the solution only after Round 2:

```bash
git switch solution
dotnet test
```
