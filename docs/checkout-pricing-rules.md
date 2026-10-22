# Checkout Pricing Rules

This is the authoritative pricing specification for checkout version 2.

## Coupon eligibility

Percentage coupons apply only to merchandise. Coupons never apply to:

- gift cards;
- shipping;
- taxes.

## Coupon validity

A coupon is valid through its `ValidUntil` date. It is expired only when the current date is later than `ValidUntil`.

Use `TimeProvider` to obtain the current date so boundary behavior can be tested deterministically.

## Maximum discount

The calculated discount must not exceed `Coupon.MaximumDiscount`.

## Architecture

- Checkout handlers orchestrate use cases.
- Discount calculations belong in `ICouponDiscountPolicy` implementations.
- `StandardCouponDiscountPolicy` is the current implementation.
- `LegacyDiscountCalculator` is obsolete and must not be used in new code.
- Do not place discount formulas directly in handlers.
