using AutoService.Billing.Domain;
using AutoService.Billing.Infrastructure;
using AutoService.Billing.Pricing;
using AutoService.Billing.Stock;
using Moq;

namespace AutoService.Billing.Tests;

public class OrderCalculatorTests
{
    private readonly Mock<IPriceList> _prices = new();
    private readonly Mock<IPartsStock> _stock = new();
    private readonly Mock<IClock> _clock = new();
    private readonly Mock<IOrderLog> _log = new();

    public OrderCalculatorTests()
    {
        _prices.Setup(p => p.GetPrice("Замена масла")).Returns(1200m);
        _prices.Setup(p => p.GetPrice("Диагностика")).Returns(900m);
        _stock.Setup(s => s.TryReserve(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
        _stock.Setup(s => s.GetPrice("OIL-5W30")).Returns(650m);
        _stock.Setup(s => s.GetPrice("FLT-OIL")).Returns(450m);
        // 1 декабря 2026 – вторник
        _clock.Setup(c => c.Today).Returns(new DateTime(2026, 12, 1));
    }

    private OrderCalculator CreateCalculator() =>
        new(_prices.Object, _stock.Object, new DiscountPolicy(), _clock.Object, _log.Object);

    private static Order CreateOrder() => new()
    {
        Id = 7,
        Services = { "Замена масла", "Диагностика" },
        Parts =
        {
            new PartLine { Article = "OIL-5W30", Quantity = 4 },
            new PartLine { Article = "FLT-OIL", Quantity = 1 }
        }
    };

    [Fact]
    public void Calculate_ServicesAndParts_ReturnsTotalWithDiscount()
    {
        var total = CreateCalculator().Calculate(CreateOrder(), ClientType.Regular);

        // (1200 + 900 + 650 * 4 + 450) * 0,95
        Assert.Equal(4892.50m, total);
    }

    [Fact]
    public void Calculate_ServicesAndParts_ReservesEveryPart()
    {
        CreateCalculator().Calculate(CreateOrder(), ClientType.New);

        _stock.Verify(s => s.TryReserve("OIL-5W30", 4), Times.Once);
        _stock.Verify(s => s.TryReserve("FLT-OIL", 1), Times.Once);
    }

    [Fact]
    public void Calculate_NullOrder_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => CreateCalculator().Calculate(null!, ClientType.New));
    }

    [Fact]
    public void Calculate_NoServices_ThrowsArgumentException()
    {
        var order = new Order { Id = 1 };

        Assert.Throws<ArgumentException>(() => CreateCalculator().Calculate(order, ClientType.New));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Calculate_WrongPartQuantity_ThrowsArgumentException(int quantity)
    {
        var order = CreateOrder();
        order.Parts[0].Quantity = quantity;

        Assert.Throws<ArgumentException>(() => CreateCalculator().Calculate(order, ClientType.New));
        _stock.Verify(s => s.TryReserve(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void Calculate_PartNotInStock_ThrowsInvalidOperationException()
    {
        _stock.Setup(s => s.TryReserve("FLT-OIL", 1)).Returns(false);

        var ex = Assert.Throws<InvalidOperationException>(
            () => CreateCalculator().Calculate(CreateOrder(), ClientType.New));
        Assert.Contains("FLT-OIL", ex.Message);
        _log.Verify(l => l.Write(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Calculate_OnSunday_AddsSurcharge()
    {
        _clock.Setup(c => c.Today).Returns(new DateTime(2026, 11, 29));
        var order = new Order { Id = 2, Services = { "Диагностика" } };

        var total = CreateCalculator().Calculate(order, ClientType.New);

        Assert.Equal(990m, total);
    }

    [Fact]
    public void Calculate_FractionalTotal_RoundsToTwoDigits()
    {
        _prices.Setup(p => p.GetPrice("Мойка")).Returns(333.33m);
        _clock.Setup(c => c.Today).Returns(new DateTime(2026, 11, 29));
        var order = new Order { Id = 3, Services = { "Мойка" } };

        // 333,33 * 0,9 * 1,1 = 329,9967
        var total = CreateCalculator().Calculate(order, ClientType.Vip);

        Assert.Equal(330.00m, total);
    }

    [Fact]
    public void Calculate_ValidOrder_WritesResultToLog()
    {
        CreateCalculator().Calculate(CreateOrder(), ClientType.Regular);

        _log.Verify(l => l.Write(It.Is<string>(m => m.StartsWith("Заказ 7 рассчитан"))), Times.Once);
    }
}
