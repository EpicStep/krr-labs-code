using AutoService.Billing.Infrastructure;

namespace AutoService.Billing.Tests;

public class InfrastructureTests
{
    [Fact]
    public void SystemClock_Today_ReturnsCurrentDate()
    {
        Assert.Equal(DateTime.Today, new SystemClock().Today);
    }

    [Fact]
    public void ConsoleOrderLog_Write_PrintsMessage()
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            new ConsoleOrderLog().Write("Заказ 1 рассчитан: 100");
        }
        finally
        {
            Console.SetOut(original);
        }

        Assert.Equal("Заказ 1 рассчитан: 100" + Environment.NewLine, writer.ToString());
    }
}
