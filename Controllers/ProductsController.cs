using Microsoft.AspNetCore.Mvc;
using ClickSambo.API.Models;
using ClickSambo.API.DTOs;

namespace ClickSambo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // URL  api/products olacak
    public class ProductsController : ControllerBase
    {
        // in-memory için geçiçi liste
    
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 25000, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Price = 500, Stock = 50 }
        };

        // GET(READ ALL)kısmı 
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(_products);
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound(new { Message = $"{id} numaralı ürün bulunamadı." });

            return Ok(product);
        }

    
        [HttpPost]
        public ActionResult<Product> Create([FromBody] ProductCreateDto dto)
        {
            
            var newId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            
            var product = new Product
            {
                Id = newId,
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock
            };

            _products.Add(product);

        
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // update 
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductCreateDto dto)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound(new { Message = "Güncellenecek ürün bulunamadı." });

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;

            return NoContent(); // 204 No Content (
        }

        // delete
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound(new { Message = "Silinecek ürün bulunamadı." });

            _products.Remove(product);
            return NoContent(); // 204 No Content
        
                
            }

    }
}