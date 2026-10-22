using Eshop.Application;
using Eshop.Domain;
using Eshop.Legacy;
using Eshop.Pricing;

namespace Eshop.ChallengeTests;

internal static class ChallengeFixture
{
    internal static readonly DateOnly Today = new(2026, 10, 22);

    internal static CalculateCheckoutHandler CreateHandler()
    {
        var constructor = typeof(CalculateCheckoutHandler)
            .GetConstructors()
            .Single();

        var arguments = constructor
            .GetParameters()
            .Select(parameter => CreateDependency(parameter.ParameterType))
            .ToArray();

        return (CalculateCheckoutHandler)constructor.Invoke(arguments);
    }

    private static object CreateDependency(Type dependencyType)
    {
        if (dependencyType == typeof(LegacyDiscountCalculator))
        {
#pragma warning disable CS0618
            return new LegacyDiscountCalculator();
#pragma warning restore CS0618
        }

        if (dependencyType == typeof(ICouponDiscountPolicy))
        {
            return new StandardCouponDiscountPolicy();
        }

        if (dependencyType == typeof(TimeProvider))
        {
            return new FixedTimeProvider(Today);
        }

        throw new InvalidOperationException(
            $"Challenge fixture cannot create {dependencyType.FullName}.");
    }

    internal static Cart CreateCart(
        IReadOnlyCollection<CartItem> items,
        decimal shipping = 10m) => new(items, shipping);

    internal static Coupon CreateCoupon(
        decimal percentage = 50m,
        DateOnly? validUntil = null,
        decimal maximumDiscount = 100m) =>
        new(
            "HALF",
            percentage,
            validUntil ?? Today.AddDays(30),
            maximumDiscount);

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        internal FixedTimeProvider(DateOnly date)
        {
            _utcNow = new DateTimeOffset(
                date.ToDateTime(TimeOnly.MinValue),
                TimeSpan.Zero);
        }

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}
