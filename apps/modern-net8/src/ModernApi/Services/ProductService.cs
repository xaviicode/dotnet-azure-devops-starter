using ModernApi.Models;

namespace ModernApi.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        Product Create(Product product);
    }

    public class ProductService : IProductService
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop",  Price = 1200.00m, Category = "Electronics", IsActive = true },
            new Product { Id = 2, Name = "Mouse",   Price = 25.00m,   Category = "Electronics", IsActive = true },
            new Product { Id = 3, Name = "Desk",    Price = 350.00m,  Category = "Furniture",   IsActive = false }
        };

        public IEnumerable<Product> GetAll() => _products.Where(p => p.IsActive);

        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public Product Create(Product product)
        {
            product.Id = _products.Max(p => p.Id) + 1;
            _products.Add(product);
            return product;
        }
    }
}
