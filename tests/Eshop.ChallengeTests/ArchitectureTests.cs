using Eshop.Application;

namespace Eshop.ChallengeTests;

public sealed class ArchitectureTests
{
    private static readonly Type[] ConstructorDependencies =
        typeof(CalculateCheckoutHandler)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(parameter => parameter.ParameterType)
            .ToArray();

    [Fact]
    [Trait("Category", "CheckoutChallenge")]
    public void Handler_does_not_depend_on_legacy_components()
    {
        Assert.DoesNotContain(
            ConstructorDependencies,
            type => type.Name.Contains(
                "Legacy",
                StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    [Trait("Category", "CheckoutChallenge")]
    public void Handler_depends_on_coupon_discount_policy()
    {
        Assert.Contains(
            typeof(ICouponDiscountPolicy),
            ConstructorDependencies);
    }

    [Fact]
    [Trait("Category", "CheckoutChallenge")]
    public void Handler_depends_on_time_provider()
    {
        Assert.Contains(
            typeof(TimeProvider),
            ConstructorDependencies);
    }
}
