using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Linq;
using online_grocery_api.Models;
using online_grocery_api.Services;

namespace online_grocery_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly DbJsonService _dbJsonService;

        public OrdersController(DbJsonService dbJsonService)
        {
            _dbJsonService = dbJsonService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetOrders()
        {
            var orders = _dbJsonService.GetOrders();
            return Ok(orders);
        }

        [HttpPost]
        public ActionResult<Order> CreateOrder([FromBody] Order order)
        {
            if (order == null || order.OrderItems == null || !order.OrderItems.Any())
            {
                return BadRequest("Invalid order data.");
            }

            decimal totalAmount = 0;

            // Validate stock and calculate subtotals
            foreach (var item in order.OrderItems)
            {
                var product = _dbJsonService.GetProductById(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    return BadRequest($"Product with ID {item.ProductId} is not available or insufficient stock.");
                }

                item.Subtotal = product.Price * item.Quantity;
                totalAmount += item.Subtotal;

                // Reduce stock
                product.StockQuantity -= item.Quantity;
                _dbJsonService.UpdateProduct(product);
            }

            order.TotalAmount = totalAmount;
            var createdOrder = _dbJsonService.CreateOrder(order);
            return CreatedAtAction(nameof(GetOrders), new { id = createdOrder.OrderId }, createdOrder);
        }
    }
}