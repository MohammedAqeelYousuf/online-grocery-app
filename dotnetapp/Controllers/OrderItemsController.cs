using Microsoft.AspNetCore.Mvc;
using dotnetapp.Data;
using dotnetapp.Models;

namespace dotnetapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IStaticDataService _dataService;

        public OrderItemsController(IStaticDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderItem>>> GetOrderItems()
        {
            try
            {
                var orderItems = _dataService.GetAllOrderItems();
                foreach (var item in orderItems)
                {
                    item.Order = _dataService.GetOrderById(item.OrderId);
                    item.Product = _dataService.GetProductById(item.ProductId);
                }
                return Ok(orderItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItem>> GetOrderItem(int id)
        {
            try
            {
                var orderItem = _dataService.GetOrderItemById(id);
                if (orderItem == null)
                    return NotFound(new { message = "Order item not found" });

                orderItem.Order = _dataService.GetOrderById(orderItem.OrderId);
                orderItem.Product = _dataService.GetProductById(orderItem.ProductId);
                return Ok(orderItem);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<OrderItem>> PostOrderItem(OrderItem orderItem)
        {
            try
            {
                if (orderItem.OrderId <= 0 || orderItem.ProductId <= 0)
                    return BadRequest(new { message = "OrderId and ProductId are required" });

                var order = _dataService.GetOrderById(orderItem.OrderId);
                var product = _dataService.GetProductById(orderItem.ProductId);

                if (order == null || product == null)
                    return BadRequest(new { message = "Invalid OrderId or ProductId" });

                _dataService.AddOrderItem(orderItem);
                orderItem.Order = order;
                orderItem.Product = product;

                return CreatedAtAction(nameof(GetOrderItem), new { id = orderItem.Id }, orderItem);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrderItem(int id, OrderItem orderItem)
        {
            try
            {
                var existingItem = _dataService.GetOrderItemById(id);
                if (existingItem == null)
                    return NotFound(new { message = "Order item not found" });

                orderItem.Id = id;
                _dataService.UpdateOrderItem(orderItem);
                return Ok(orderItem);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            try
            {
                var orderItem = _dataService.GetOrderItemById(id);
                if (orderItem == null)
                    return NotFound(new { message = "Order item not found" });

                _dataService.DeleteOrderItem(id);
                return Ok(new { message = "Order item deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}