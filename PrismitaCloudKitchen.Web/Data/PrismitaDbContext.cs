using Microsoft.EntityFrameworkCore;
using PrismitaCloudKitchen.Web.Models;

public class PrismitaDbContext : DbContext
{
    public PrismitaDbContext(DbContextOptions<PrismitaDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Relationships
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.MenuItem)
            .WithMany(mi => mi.OrderItems)
            .HasForeignKey(oi => oi.MenuItemId);

        modelBuilder.Entity<Cart>()
            .HasOne(c => c.User)
            .WithMany(u => u.Carts)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Cart>()
            .HasOne(c => c.MenuItem)
            .WithMany(mi => mi.Carts)
            .HasForeignKey(c => c.MenuItemId);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Order)
            .WithOne(o => o.Payment)
            .HasForeignKey<Payment>(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void EnsureSeedData()
    {
        if (Users.Any()) return;

        // Seed Users
        var customers = new[]
        {
            new User { Email = "customer@test.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Name = "John Doe", Phone = "9876543210", Role = "Customer" },
            new User { Email = "admin@test.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Name = "Admin User", Phone = "9876543211", Role = "Admin" }
        };

        Users.AddRange(customers);
        SaveChanges();

        // Seed Menu Items
        var menuItems = new[]
        {
            new MenuItem { Name = "Chicken Biryani", Price = 250, Category = "Biryani", Description = "Fragrant rice with tender chicken", Stock = 50 },
            new MenuItem { Name = "Veg Biryani", Price = 180, Category = "Biryani", Description = "Mixed vegetables in fragrant rice", Stock = 50 },
            new MenuItem { Name = "Mutton Biryani", Price = 300, Category = "Biryani", Description = "Premium mutton biryani", Stock = 30 },
            new MenuItem { Name = "Butter Chicken", Price = 280, Category = "Curries", Description = "Creamy tomato-based curry", Stock = 40 },
            new MenuItem { Name = "Paneer Tikka Masala", Price = 220, Category = "Curries", Description = "Cottage cheese in spiced gravy", Stock = 40 },
            new MenuItem { Name = "Garlic Naan", Price = 40, Category = "Breads", Description = "Soft bread with garlic butter", Stock = 100 },
            new MenuItem { Name = "Coke 2L", Price = 80, Category = "Beverages", Description = "Cold drink", Stock = 60 },
            new MenuItem { Name = "Iced Tea", Price = 60, Category = "Beverages", Description = "Fresh iced tea", Stock = 60 }
        };

        MenuItems.AddRange(menuItems);
        SaveChanges();
    }
}
