using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiceTracker.Domain.Entities;
using ServiceTracker.Domain.Identity;

namespace ServiceTracker.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Service> Services { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // =========================
            // Invoice
            // =========================
            builder.Entity<Invoice>(entity =>
            {
                entity.HasKey(i => i.Id);

                entity.Property(i => i.Amount)
                      .HasPrecision(18, 2) 
                      .IsRequired();

                entity.Property(i => i.Date)
                      .IsRequired();

                entity.Property(i => i.IsPaid)
                      .IsRequired();

                // Relación con Service
                entity.HasOne(i => i.Service)
                  .WithMany()
                  .HasForeignKey(i => i.ServiceId)
                  .OnDelete(DeleteBehavior.Restrict);

                // Relación con Usuario (Identity)
                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(i => i.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

            });

            // =========================
            // Service
            // =========================
            builder.Entity<Service>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.Name)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.HasIndex(s => s.Name)
                      .IsUnique();

                entity.Property(s => s.IsActive)
                      .HasDefaultValue(true);
            });
        }

    }
}
