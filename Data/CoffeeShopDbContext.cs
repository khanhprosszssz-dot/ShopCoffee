using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;

namespace coffeeshop.Data
{
    public class CoffeeshopDbContext : DbContext
    {
        public CoffeeshopDbContext(DbContextOptions<CoffeeshopDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "America",
                    Price = 25,
                    Detail = "Classic Americano coffee",
                    ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp",
                    IsTrendingProduct = true 
                },
                new Product
                {
                    Id = 2,
                    Name = "Vietnam",
                    Price = 20,
                    Detail = "Traditional Vietnamese Milk Coffee",
                    ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp",
                    IsTrendingProduct = true 
                },
                new Product
                {
                    Id = 3,
                    Name = "United Kingdom",
                    Price = 15,
                    Detail = "British style latte",
                    ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp",
                    IsTrendingProduct = false 
                }
            );
        }
    }
}