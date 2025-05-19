using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment3_API.Models;

namespace Assignment3_API.Controllers
{
    [Route("products")] //changed from default to be more intuitive
    [ApiController]
    public class StoreController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StoreController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products
            .Include(p => p.Brand)
            .Include(p => p.ProductType)
            .Select(p => new
            {
                p.ProductId,
                p.Name,
                p.Price,
                Description = p.Description,
                Brand = p.Brand.Name,
                ProductType = p.ProductType.Name,
            p.Image
            })
            .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProduct", new { id = product.ProductId }, product);
        }

        [HttpGet("productCountByBrand")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductCountByBrand() {
            var result = await _context.Products
                .Include(p => p.Brand)
                .GroupBy(p => p.Brand.Name)
                .Select(g => new
                {
                    Brand = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("productCountByType")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductCountByType() {
            var result = await _context.Products
                .Include(p => p.ProductType)
                .GroupBy(p => p.ProductType.Name)
                .Select(g => new
                {
                    ProductType = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("topTenExpensiveProducts")]
        public async Task<ActionResult<IEnumerable<Product>>> GetTopExpensiveProducts() {
            var result = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductType)
                .OrderByDescending(p => p.Price)
                .Take(10)
                .Select(p => new
                {
                    p.Name,
                    Price = p.Price.ToString("C2", new System.Globalization.CultureInfo("en-ZA")),
                    Brand = p.Brand.Name,
                    Type = p.ProductType.Name,
                    p.Description,
                    p.Image
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
