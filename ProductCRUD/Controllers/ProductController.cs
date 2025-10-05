using Microsoft.AspNetCore.Mvc;
using Practical_7.Models;

namespace Practical_7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static readonly List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 55000, Stock = 10 },
            new Product { Id = 2, Name = "Chair", Category = "Furniture", Price = 2500, Stock = 50 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(Products);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public ActionResult<Product> Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (product.Id == 0)
            {
                var nextId = Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
                product.Id = nextId;
            }
            else if (Products.Any(p => p.Id == product.Id))
            {
                return BadRequest($"Product with Id {product.Id} already exists.");
            }

            Products.Add(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id:int}")]
        public ActionResult Update(int id, [FromBody] Product updated)
        {
            if (id <= 0 || updated == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var existing = Products.FirstOrDefault(p => p.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = updated.Name;
            existing.Category = updated.Category;
            existing.Price = updated.Price;
            existing.Stock = updated.Stock;

            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public ActionResult Delete(int id)
        {
            var existing = Products.FirstOrDefault(p => p.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            Products.Remove(existing);
            return NoContent();
        }
    }
}