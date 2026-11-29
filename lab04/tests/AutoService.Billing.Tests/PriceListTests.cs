using AutoService.Billing.Pricing;

namespace AutoService.Billing.Tests;

public class PriceListTests
{
    [Fact]
    public void GetPrice_ExistingService_ReturnsPrice()
    {
        var prices = new PriceList();
        prices.SetPrice("Диагностика", 900m);

        Assert.Equal(900m, prices.GetPrice("Диагностика"));
    }

    [Fact]
    public void SetPrice_SameServiceTwice_KeepsLastPrice()
    {
        var prices = new PriceList();
        prices.SetPrice("Диагностика", 900m);
        prices.SetPrice("Диагностика", 1000m);

        Assert.Equal(1000m, prices.GetPrice("Диагностика"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetPrice_EmptyName_ThrowsArgumentException(string service)
    {
        var prices = new PriceList();

        Assert.Throws<ArgumentException>(() => prices.SetPrice(service, 100m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void SetPrice_NotPositivePrice_ThrowsArgumentOutOfRangeException(int price)
    {
        var prices = new PriceList();

        Assert.Throws<ArgumentOutOfRangeException>(() => prices.SetPrice("Мойка", price));
    }

    [Fact]
    public void GetPrice_UnknownService_ThrowsKeyNotFoundException()
    {
        var prices = new PriceList();

        Assert.Throws<KeyNotFoundException>(() => prices.GetPrice("Покраска"));
    }
}
