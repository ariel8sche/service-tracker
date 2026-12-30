using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ServiceTracker.Domain.Entities;
using ServiceTracker.Domain.Identity;
using ServiceTracker.Infrastructure.Services;
using ServiceTracker.Web.Data;

namespace ServiceTracker.Tests.ServiceStatistics;

public class InvoiceServiceStatisticsTests
{
    [Fact]
    public async Task GetServiceStatisticsAsync_OtrosUsuariosYServicios_SoloCuentaLasFacturasPropias()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ApplicationDbContext(options);
        await context.Database.EnsureCreatedAsync();

        context.Users.AddRange(
            Usuario("ana"),
            Usuario("beto"));

        var luz = new Service { Name = "Luz" };
        var gas = new Service { Name = "Gas" };

        context.Invoices.AddRange(
            Factura("ana", luz, 100),
            Factura("ana", gas, 500),
            Factura("beto", luz, 900));

        await context.SaveChangesAsync();

        var resultado = await new InvoiceService(context).GetServiceStatisticsAsync("ana", luz.Id);

        Assert.Equal(1, resultado.InvoiceCount);
        Assert.Equal(100, resultado.TotalSpent);
    }

    private static ApplicationUser Usuario(string id) => new()
    {
        Id = id,
        UserName = id,
        Name = id,
        Address = "Calle 1",
        City = "Ciudad",
        Country = "País"
    };

    private static Invoice Factura(string userId, Service service, decimal monto) => new()
    {
        UserId = userId,
        Service = service,
        Amount = monto,
        Date = new DateTime(2026, 6, 10),
        OriginalFilePath = "/uploads/invoices/prueba.pdf"
    };
}
