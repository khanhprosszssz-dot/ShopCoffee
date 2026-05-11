using coffeeshop.Data;
using CoffeeShop.Models;
using CoffeeShop.Models.Interfaces;

namespace CoffeeShop.Models.Services
{
    public class ProductRepository : IProductRepository
    {
        private readonly CoffeeshopDbContext _dbContext;

        
        public ProductRepository(CoffeeshopDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        
        public IEnumerable<Product> GetAllProducts()
        {
            return _dbContext.Products;
        }

        
        public IEnumerable<Product> GetTrendingProducts()
        {
            return _dbContext.Products.Where(p => p.IsTrendingProduct);
        }
        
        
        public Product GetProductDetail(int id)
        {
            return _dbContext.Products.FirstOrDefault(p => p.Id == id);
        }
    }
}