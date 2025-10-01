using Microsoft.EntityFrameworkCore;
using Voultech.OrdersApi.Domain.Entities;

namespace Voultech.OrdersApi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Productos => Set<Product>();
    public DbSet<Orden> Ordenes => Set<Orden>();
    public DbSet<OrderItem> OrdenItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Nombre).IsRequired();
            e.Property(p => p.Precio).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Orden>(e =>
        {
            e.Property(o => o.Cliente).IsRequired();
            e.Property(o => o.Total).HasColumnType("decimal(18,2)");

            e.HasMany(o => o.Items)
             .WithOne(i => i.Orden!)
             .HasForeignKey(i => i.OrdenId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.HasOne(i => i.Producto)
             .WithMany()
             .HasForeignKey(i => i.ProductoId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}