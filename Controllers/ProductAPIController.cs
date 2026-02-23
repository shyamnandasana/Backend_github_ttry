using Demo.DTOs;
using Demo.Models;
using Demo.DTOs;
using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Demo.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAPIController : ControllerBase
    {
        private readonly DBContext _context;

        public ProductAPIController(DBContext context)
        {
            _context = context;
        }

        // GET ALL PRODUCTS WITH USER NAME
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products
                .Include(p => p.User)
                .Select(p => new ProductDisplayDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    UserId = p.UserId,
                    UserName = p.User.UserName
                })
                .ToListAsync();

            return Ok(products);
        }

        //Get by Id 
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var product = await _context.Products
                .Where(p => p.ProductId == id)
                .Select(p => new ProductDisplayDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    UserId = p.UserId,
                    UserName = p.User.UserName
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound(new { msg = "User not found" });

            return Ok(product);
        }

        //Insert Product
        [HttpPost]
        public async Task<IActionResult> AddNewProduct(ProductInsertDTO newProduct)
        {
            var product = new Product
            {
                ProductName = newProduct.ProductName,
                Price = newProduct.Price,
                UserId= newProduct.UserId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        //Update Product
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductUpdateDTO updatedProduct)
        {
            var user = await _context.Products.FindAsync(id);
            if (user == null)
                return BadRequest(new { msg = "User not found" });

            user.ProductName = updatedProduct.ProductName;
            user.Price = updatedProduct.Price;           
            user.UserId = (updatedProduct.UserId);           
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        //Delete Product
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return BadRequest(new { msg = "User not found" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        


    }
}
