using Microsoft.EntityFrameworkCore;
using payyadevara.Models;

namespace payyadevara.Data;

public class ProjectContext(DbContextOptions<ProjectContext> options) : DbContext(options)
{
    public DbSet<Users> Users => Set<Users>();
    public DbSet<Categories> Categories => Set<Categories>();
    public DbSet<Products> Products => Set<Products>();
    public DbSet<CartItems> CartItems => Set<CartItems>();
    public DbSet<Orders> Orders => Set<Orders>();
    public DbSet<OrderDetails> OrderDetails => Set<OrderDetails>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Users>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Categories>().HasIndex(x => x.CategoryName).IsUnique();
        modelBuilder.Entity<Products>().HasIndex(x => x.ProductName).IsUnique();
        modelBuilder.Entity<CartItems>()
            .HasIndex(x => new { x.UserID, x.ProductID })
            .IsUnique();

        modelBuilder.Entity<CartItems>()
            .HasOne(x => x.User)
            .WithMany(x => x.CartItems)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<CartItems>()
            .HasOne(x => x.Product)
            .WithMany(x => x.CartItems)
            .HasForeignKey(x => x.ProductID)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Orders>()
            .HasOne(x => x.User)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetails>()
            .HasOne(x => x.Order)
            .WithMany(x => x.OrderDetails)
            .HasForeignKey(x => x.OrderID)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderDetails>()
            .HasOne(x => x.Product)
            .WithMany(x => x.OrderDetails)
            .HasForeignKey(x => x.ProductID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Categories>().HasData(
            new Categories { CategoryID = 1, CategoryName = "Electronics" },
            new Categories { CategoryID = 2, CategoryName = "Books" });
        modelBuilder.Entity<Products>().HasData(
            new Products
            {
                ProductID = 1,
                ProductName = "Wireless Mouse",
                Description = "Simple wireless mouse",
                CategoryID = 1,
                Price = 799m,
                AvailableQuantity = 25
            },
            new Products
            {
                ProductID = 2,
                ProductName = "ASP.NET Core Guide",
                Description = "Beginner guide to ASP.NET Core",
                CategoryID = 2,
                Price = 499m,
                AvailableQuantity = 20
            });
    }
}