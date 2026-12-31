using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Domain.Entities;
using ServiceTracker.Domain.Identity;
using ServiceTracker.Infrastructure.Services;
using ServiceTracker.Web.Data;

namespace ServiceTracker.Tests.Services;

// xUnit crea una instancia nueva de esta clase para cada test,
// así que cada uno empieza con su propia base de datos.
public class InvoiceServiceTests : IAsyncLifetime
{
    private const string UserId = "ana";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private ApplicationDbContext _context = null!;
    private InvoiceService _invoiceService = null!;

    // Se ejecuta antes de cada test.
    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        await _context.Database.EnsureCreatedAsync();

        _context.Users.Add(new ApplicationUser
        {
            Id = UserId,
            UserName = UserId,
            Name = "Ana",
            Address = "Calle 1",
            City = "Ciudad",
            Country = "País"
        });
        await _context.SaveChangesAsync();

        _invoiceService = new InvoiceService(_context);
    }

    // Se ejecuta después de cada test.
    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task CreateAsync_ServicioInactivo_LanzaExcepcionYNoGuardaLaFactura()
    {
        // Arrange
        var servicio = await CrearServicioAsync("Gas", activo: false);
        var factura = NuevaFactura(servicio.Id);

        // Act
        var error = await Assert.ThrowsAsync<Exception>(
            () => _invoiceService.CreateAsync(factura, UserId));

        // Assert
        Assert.Equal("Service not found.", error.Message);
        Assert.Equal(0, await _context.Invoices.CountAsync());
    }

    private async Task<Service> CrearServicioAsync(string nombre, bool activo = true)
    {
        var servicio = new Service { Name = nombre, IsActive = activo };

        _context.Services.Add(servicio);
        await _context.SaveChangesAsync();

        return servicio;
    }

    private static CreateInvoiceDto NuevaFactura(int serviceId) => new()
    {
        ServiceId = serviceId,
        Amount = 1500.50m,
        Date = new DateTime(2026, 6, 10),
        OriginalFilePath = "/uploads/invoices/prueba.pdf"
    };
}
