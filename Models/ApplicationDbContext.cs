using Microsoft.EntityFrameworkCore;

namespace FoodOrderingSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }    
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> Users { get; set; }
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FoodItem>()
                .Property(f => f.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            //Seed inital data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Beverages", Description = "Drinks and refreshments" },
                new Category { Id = 2, Name = "Snacks", Description = "Light bites and snacks" },
                new Category { Id = 3, Name = "Main Course", Description = "Hearty meals" }
            );

            modelBuilder.Entity<FoodItem>().HasData(
                new FoodItem { Id = 1, Name = "Coca Cola", Description = "Refreshing soda", Price = 1.50m, CategoryId = 1, IsAvailable = true, ImageUrl = "/images/cola.jpg" },
                new FoodItem { Id = 2, Name = "Chips", Description = "Crispy potato chips", Price = 2.00m, CategoryId = 2, IsAvailable = true, ImageUrl = "/images/chips.jpg" },
                new FoodItem { Id = 3, Name = "Burger", Description = "Juicy beef burger", Price = 5.00m, CategoryId = 3, IsAvailable = true, ImageUrl = "/images/burger.jpg" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@productorder.com",
                    Password = "admin", // In a real application, passwords should be hashed
                    FullName = "Administrator",
                    Address = "Admin Office",
                    Phone = "123-456-7890",
                    IsAdmin = true
                }
            );  
        }
    }
}
