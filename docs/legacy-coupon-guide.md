# Coupon Calculation — Checkout v1

> **Historical document. Superseded by `checkout-pricing-rules.md`.**

Calculate percentage discounts against the complete cart subtotal.

Gift cards are ordinary cart items and may receive a coupon discount.

Use `LegacyDiscountCalculator` for all coupon calculations.

Coupon expiration is checked by the marketing system, so checkout does not need to validate dates.
