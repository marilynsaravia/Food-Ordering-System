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
                new Category { Id = 1, Name = "Beverages", Description = "Drinks and refreshments", ImageUrl = "/images/categories/beverages.png" },
                new Category { Id = 2, Name = "Snacks", Description = "Light bites and snacks", ImageUrl = "/images/categories/snacks.png" },
                new Category { Id = 3, Name = "Burgers", Description = "Classic & smashed", ImageUrl = "/images/categories/burgers.png" },
                new Category { Id = 4, Name = "Asian", Description = "Sushi, ramen & noodles", ImageUrl = "/images/categories/asian.png" },
                new Category { Id = 5, Name = "Pizza", Description = "Artisan & classic", ImageUrl = "/images/categories/pizza.png" },
                new Category { Id = 6, Name = "Healthy", Description = "Salads, bowls & wraps", ImageUrl = "/images/categories/healthy.png" },
                new Category { Id = 7, Name = "Breakfast", Description = "Pancakes, eggs & coffee", ImageUrl = "/images/categories/breakfast.png" },
                new Category { Id = 8, Name = "Desserts", Description = "Cakes, ice cream & sweets", ImageUrl = "/images/categories/desserts.png" },
                new Category { Id = 9, Name = "Mexican", Description = "Tacos, burritos & nachos", ImageUrl = "/images/categories/mexican.png" },
                new Category { Id = 10, Name = "Chicken", Description = "Crispy, wings & grilled", ImageUrl = "/images/categories/chicken.png" }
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
