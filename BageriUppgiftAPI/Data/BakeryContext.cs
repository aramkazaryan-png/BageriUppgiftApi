using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Data;

public class BakeryContext : DbContext
{
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<RawMaterial> RawMaterials { get; set; }
    public DbSet<SupplierSupply> SupplierSupplies { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    public BakeryContext(DbContextOptions<BakeryContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RawMaterial>()
            .HasKey(r => r.ArticleNo);

        modelBuilder.Entity<SupplierSupply>()
            .HasKey(ss => new { ss.SupplierId, ss.ArticleNo });

        modelBuilder.Entity<SupplierSupply>()
            .HasOne(ss => ss.Supplier)
            .WithMany(s => s.SupplierSupplies)
            .HasForeignKey(ss => ss.SupplierId);

        modelBuilder.Entity<SupplierSupply>()
            .HasOne(ss => ss.RawMaterial)
            .WithMany(r => r.SupplierSupplies)
            .HasForeignKey(ss => ss.ArticleNo);

        modelBuilder.Entity<RecipeIngredient>()
            .HasKey(ri => new { ri.ProductId, ri.ArticleNo });

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Product)
            .WithMany(p => p.RecipeIngredients)
            .HasForeignKey(ri => ri.ProductId);

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.RawMaterial)
            .WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.ArticleNo);

        modelBuilder.Entity<Inventory>()
            .HasKey(i => i.ArticleNo);

        modelBuilder.Entity<Inventory>()
            .HasOne(i => i.RawMaterial)
            .WithOne(r => r.Inventory)
            .HasForeignKey<Inventory>(i => i.ArticleNo);

        modelBuilder.Entity<Purchase>()
            .HasOne(p => p.RawMaterial)
            .WithMany(r => r.Purchases)
            .HasForeignKey(p => p.ArticleNo);

        modelBuilder.Entity<Purchase>()
            .HasOne(p => p.Supplier)
            .WithMany(s => s.Purchases)
            .HasForeignKey(p => p.SupplierId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId);

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.TotalPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");
    }
}
