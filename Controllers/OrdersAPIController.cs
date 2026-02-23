using Demo.DTOs;
using Demo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersAPIController : ControllerBase
    {
        private readonly DBContext _context;

        public OrdersAPIController(DBContext context)
        {
            _context = context;
        }

        //Get All
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Product)
                .Select(o => new OrderDisplayDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    Quantity = o.Quantity,
                    UserId = o.UserId,
                    UserName = o.User.UserName,
                    ProductId = o.ProductId,
                    ProductName = o.Product.ProductName 
                })
                .ToListAsync();

            return Ok(orders);
        }

        //Getby Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Product)
                .Where(o => o.OrderId == id)
                .Select(o => new OrderDisplayDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    Quantity = o.Quantity,
                    UserId = o.UserId,
                    UserName = o.User.UserName,
                    ProductId = o.ProductId,
                    ProductName = o.Product.ProductName
                })
                .FirstOrDefaultAsync();

            if (order == null)
                return NotFound(new { msg = "Order not found" });

            return Ok(order);
        }

        //Insert Order
        [HttpPost]
        public async Task<IActionResult> AddNewOrder(OrderInsertDTO newOrder)
        {
            var order = new Order
            {
                Quantity = newOrder.Quantity,
                UserId = newOrder.UserId,
                ProductId = newOrder.ProductId,
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return Ok(order);
        }

        //Update Order
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, OrderUpdateDTO updatedOrder)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return BadRequest(new { msg = "Order not found" });

            order.Quantity = updatedOrder.Quantity;
            order.UserId = updatedOrder.UserId;
            order.ProductId = updatedOrder.ProductId;

            await _context.SaveChangesAsync();
            return Ok(order);
        }

        //Delete Product
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderById(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return BadRequest(new { msg = "Order not found" });

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return Ok(order);
        }
    }
}