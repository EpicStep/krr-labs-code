using AutoService.Billing.Stock;

namespace AutoService.Billing.Tests;

public class PartsWarehouseTests
{
    private static PartsWarehouse CreateWarehouse() => new(new()
    {
        ["BRK-PAD"] = (2300m, 4)
    });

    [Fact]
    public void GetPrice_ExistingArticle_ReturnsPrice()
    {
        Assert.Equal(2300m, CreateWarehouse().GetPrice("BRK-PAD"));
    }

    [Fact]
    public void GetPrice_UnknownArticle_ThrowsKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() => CreateWarehouse().GetPrice("XXX"));
    }

    [Fact]
    public void TryReserve_EnoughParts_ReturnsTrueAndDecreasesQuantity()
    {
        var warehouse = CreateWarehouse();

        Assert.True(warehouse.TryReserve("BRK-PAD", 3));
        Assert.Equal(1, warehouse.GetQuantity("BRK-PAD"));
    }

    [Fact]
    public void TryReserve_NotEnoughParts_ReturnsFalseAndKeepsQuantity()
    {
        var warehouse = CreateWarehouse();

        Assert.False(warehouse.TryReserve("BRK-PAD", 5));
        Assert.Equal(4, warehouse.GetQuantity("BRK-PAD"));
    }

    [Fact]
    public void TryReserve_UnknownArticle_ReturnsFalse()
    {
        Assert.False(CreateWarehouse().TryReserve("XXX", 1));
    }

    [Fact]
    public void GetQuantity_UnknownArticle_ReturnsZero()
    {
        Assert.Equal(0, CreateWarehouse().GetQuantity("XXX"));
    }
}
