using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Infrastructure.Services;

namespace ServiceTracker.Tests.ServiceStatistics;

public class ServiceStatisticsCalculatorTests
{
    private static InvoiceDto Factura(string fecha, decimal monto, bool pagada = true) =>
        new() { Date = DateTime.Parse(fecha), Amount = monto, IsPaid = pagada };

    [Theory]
    [InlineData(100, 150, 50, 50)]       // subió
    [InlineData(100, 80, -20, -20)]      // bajó
    [InlineData(100, 100, 0, 0)]         // igual
    [InlineData(300, 400, 100, 33.3)]    // redondea a un decimal
    public void Calculate_DosMeses_CalculaLaVariacionEnPesosYPorcentaje(
        decimal anterior, decimal actual, decimal pesos, decimal porcentaje)
    {
        var resultado = ServiceStatisticsCalculator.Calculate(
            [Factura("2026-05-10", anterior), Factura("2026-06-10", actual)]);

        Assert.Equal(pesos, resultado.MonthlyChange!.Amount);
        Assert.Equal(porcentaje, resultado.MonthlyChange.Percentage);
    }

    [Fact]
    public void Calculate_MesAnteriorEnCero_NoInventaUnPorcentaje()
    {
        var resultado = ServiceStatisticsCalculator.Calculate(
            [Factura("2026-05-10", 0), Factura("2026-06-10", 150)]);

        Assert.Equal(150, resultado.MonthlyChange!.Amount);
        Assert.Null(resultado.MonthlyChange.Percentage);
    }

    [Fact]
    public void Calculate_SinFacturas_DevuelveEstadisticasVacias()
    {
        var resultado = ServiceStatisticsCalculator.Calculate([]);

        Assert.Equal(0, resultado.InvoiceCount);
        Assert.Equal(0, resultado.TotalSpent);
        Assert.Null(resultado.HighestExpense);
        Assert.Null(resultado.MonthlyChange);
        Assert.Empty(resultado.Months);
    }

    [Fact]
    public void Calculate_UnSoloMes_NoTieneVariacion()
    {
        var resultado = ServiceStatisticsCalculator.Calculate([Factura("2026-06-10", 150)]);

        Assert.Null(resultado.MonthlyChange);
        Assert.Null(resultado.YearlyChange);
        Assert.Equal(150, resultado.HighestExpense!.TotalAmount);
        Assert.Equal(150, resultado.LowestExpense!.TotalAmount);
    }

    [Fact]
    public void Calculate_VariasFacturasEnUnMes_LasSumaAntesDeComparar()
    {
        var resultado = ServiceStatisticsCalculator.Calculate(
            [Factura("2026-06-20", 90), Factura("2026-05-10", 100), Factura("2026-06-01", 60)]);

        Assert.Equal(2, resultado.Months.Count);
        Assert.Equal(50, resultado.MonthlyChange!.Amount);
        Assert.Equal(125, resultado.AverageExpense);
    }

    [Fact]
    public void Calculate_MesesSinFacturas_ComparaConElUltimoMesConFacturas()
    {
        var resultado = ServiceStatisticsCalculator.Calculate(
            [Factura("2026-03-10", 100), Factura("2026-06-10", 110)]);

        Assert.Equal(new DateTime(2026, 3, 1), resultado.MonthlyChange!.FromMonth);
        Assert.Equal(new DateTime(2026, 6, 1), resultado.MonthlyChange.ToMonth);
    }

    [Fact]
    public void Calculate_MismoMesDelAnioAnterior_CalculaLaVariacionInteranual()
    {
        var resultado = ServiceStatisticsCalculator.Calculate(
            [Factura("2025-06-10", 100), Factura("2026-05-10", 200), Factura("2026-06-10", 250)]);

        Assert.Equal(150, resultado.YearlyChange!.Amount);
        Assert.Equal(150, resultado.YearlyChange.Percentage);
        Assert.Equal(25, resultado.MonthlyChange!.Percentage);
    }

    [Fact]
    public void Calculate_FacturasPagasYPendientes_CalculaTotalesYExtremos()
    {
        var resultado = ServiceStatisticsCalculator.Calculate(
            [Factura("2026-04-10", 100), Factura("2026-05-10", 300, pagada: false), Factura("2026-06-10", 200)]);

        Assert.Equal(3, resultado.InvoiceCount);
        Assert.Equal(600, resultado.TotalSpent);
        Assert.Equal(300, resultado.PendingAmount);
        Assert.Equal(new DateTime(2026, 5, 1), resultado.HighestExpense!.Month);
        Assert.Equal(new DateTime(2026, 4, 1), resultado.LowestExpense!.Month);
    }
}
