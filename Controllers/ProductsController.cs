using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClickSambo.API.Data;
using ClickSambo.API.Models;

namespace ClickSambo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public class ProductInputModel
        {
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,ApiUser")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductInputModel model)
        {
            var product = new Product
            {
                Name = model.Name,
                Price = model.Price
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductInputModel model)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound("Ürün bulunamadı.");

            product.Name = model.Name;
            product.Price = model.Price;

            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound("Ürün bulunamadı.");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok("Ürün başarıyla silindi.");
        }
    }
}