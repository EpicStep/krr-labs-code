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
}
