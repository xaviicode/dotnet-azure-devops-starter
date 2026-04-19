using ModernApi.Models;
using ModernApi.Services;

namespace ModernApi.Tests
{
    public class ProductServiceTests
    {
        private readonly IProductService _service;

        public ProductServiceTests()
        {
            _service = new ProductService();
        }

        [Fact]
        public void GetAll_ReturnsOnlyActiveProducts()
        {
            var result = _service.GetAll().ToList();
            Assert.All(result, p => Assert.True(p.IsActive));
        }

        [Fact]
        public void GetById_ExistingId_ReturnsProduct()
        {
            var product = _service.GetById(1);
            Assert.NotNull(product);
            Assert.Equal(1, product.Id);
        }

        [Fact]
        public void GetById_NonExistingId_ReturnsNull()
        {
            var product = _service.GetById(999);
            Assert.Null(product);
        }

        [Fact]
        public void Create_ValidProduct_AssignsIdAndReturns()
        {
            var newProduct = new Product { Name = "Keyboard", Price = 80m, Category = "Electronics" };
            var created = _service.Create(newProduct);
            Assert.True(created.Id > 0);
            Assert.Equal("Keyboard", created.Name);
        }
    }
}
