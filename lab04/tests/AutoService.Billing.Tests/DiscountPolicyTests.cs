using AutoService.Billing.Domain;
using AutoService.Billing.Pricing;

namespace AutoService.Billing.Tests;

public class DiscountPolicyTests
{
    private readonly DiscountPolicy _policy = new();

    [Theory]
    [InlineData(ClientType.New, 1000, 1000)]
    [InlineData(ClientType.Regular, 1000, 950)]
    [InlineData(ClientType.Vip, 1000, 900)]
    public void Apply_KnownClientType_ReturnsDiscountedTotal(ClientType type, int total, int expected)
    {
        Assert.Equal((decimal)expected, _policy.Apply(total, type));
    }

    [Fact]
    public void Apply_UnknownClientType_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _policy.Apply(1000m, (ClientType)99));
    }
}
