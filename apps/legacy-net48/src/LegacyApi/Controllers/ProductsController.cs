using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using LegacyApi.Models;

namespace LegacyApi.Controllers
{
    [RoutePrefix("api/products")]
    public class ProductsController : ApiController
    {
        private static readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop",  Price = 1200.00m, Category = "Electronics", IsActive = true },
            new Product { Id = 2, Name = "Mouse",   Price = 25.00m,   Category = "Electronics", IsActive = true },
            new Product { Id = 3, Name = "Desk",    Price = 350.00m,  Category = "Furniture",   IsActive = false }
        };

        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(_products.Where(p => p.IsActive));
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] Product product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.Name))
                return BadRequest("Product name is required.");

            product.Id = _products.Max(p => p.Id) + 1;
            product.IsActive = true;
            _products.Add(product);
            return Created($"api/products/{product.Id}", product);
        }

        [HttpGet, Route("health")]
        public IHttpActionResult Health()
        {
            return Ok(new { status = "healthy", framework = ".NET Framework 4.8" });
        }
    }
}
