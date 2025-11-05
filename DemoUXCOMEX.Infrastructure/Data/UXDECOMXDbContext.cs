using DemoUXCOMEX.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoUXCOMEX.Infrastructure.Data;

public class UXDECOMXDbContext : DbContext
{
    public UXDECOMXDbContext(DbContextOptions<UXDECOMXDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cliente
        var clienteEntity = modelBuilder.Entity<Customer>();
        clienteEntity.ToTable("Customers");
        clienteEntity.HasKey(c => c.Id);
        clienteEntity.Property(c => c.Name).HasColumnName("Name").IsRequired().HasMaxLength(100);
        clienteEntity.Property(c => c.Email).HasColumnName("Email").IsRequired().HasMaxLength(100);
        clienteEntity.Property(c => c.Phone).HasColumnName("Phone").HasMaxLength(20);
        clienteEntity.Property(c => c.CreatedAt).HasColumnName("CreatedAt").IsRequired();

        // Produto
        var produtoEntity = modelBuilder.Entity<Product>();
        produtoEntity.ToTable("Products");
        produtoEntity.HasKey(p => p.Id);
        produtoEntity.Property(p => p.Name).HasColumnName("Name").IsRequired().HasMaxLength(100);
        produtoEntity.Property(p => p.Description).HasColumnName("Description").HasMaxLength(255);
        produtoEntity.Property(p => p.Price).HasColumnName("Price").IsRequired().HasColumnType("decimal(18,2)");
        produtoEntity.Property(p => p.Stock).HasColumnName("Stock").IsRequired();

        // Pedido
        var pedidoEntity = modelBuilder.Entity<Order>();
        pedidoEntity.ToTable("Orders");
        pedidoEntity.HasKey(o => o.Id);
        pedidoEntity.Property(o => o.Customer_Id).HasColumnName("Customer_Id").IsRequired();
        pedidoEntity.Property(o => o.OrderDate).HasColumnName("OrderDate").IsRequired();
        pedidoEntity.Property(o => o.Total).HasColumnName("Total").IsRequired().HasColumnType("decimal(18,2)");
        pedidoEntity.Property(o => o.Status).HasColumnName("Status").IsRequired().HasMaxLength(20);
    }
}