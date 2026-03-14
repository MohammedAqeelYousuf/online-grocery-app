using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using dotnetapp.Models;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "http://localhost:8080/api/orders";

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient();
        }

        // GET: api/orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders(CancellationToken ct)
        {
            try
            {
                var orders = await _http.GetFromJsonAsync<IEnumerable<Order>>(BaseUrl, cancellationToken: ct);
                return Ok(orders);
            }
            catch
            {
                return StatusCode(500, "Error fetching orders");
            }
        }

        // POST: api/orders
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] Order order, CancellationToken ct)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync(BaseUrl, order, ct);
                if (!resp.IsSuccessStatusCode)
                    return StatusCode((int)resp.StatusCode, await resp.Content.ReadAsStringAsync(ct));
                var created = await resp.Content.ReadFromJsonAsync<Order>(cancellationToken: ct);
                return CreatedAtAction(nameof(GetOrders), new { id = created?.OrderId }, created);
            }
            catch
            {
                return StatusCode(500, "Error creating order");
            }
        }
    }
}


        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient();
        }

        // ---------- Basic models (aligning with your earlier classes) ----------
        public class Order
        {
            public int OrderId { get; set; }
            public string CustomerName { get; set; }
            public System.DateTime OrderDate { get; set; }
            public decimal TotalAmount { get; set; }
        }

        public class OrderItem
        {
            public int OrderItemId { get; set; }
            public int OrderId { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal Subtotal { get; set; }
        }

        // ---------- Optional DTOs ----------
        public class CreateOrderDto
        {
            public string CustomerName { get; set; }
            public System.DateTime OrderDate { get; set; }
            public List<OrderItemDto> Items { get; set; } = new();
        }

        public class UpdateOrderDto
        {
            public string? CustomerName { get; set; }
            public System.DateTime? OrderDate { get; set; }
            public decimal? TotalAmount { get; set; }
        }

        public class OrderItemDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal Subtotal { get; set; }
        }

        public class OrderWithItems
        {
            public Order Order { get; set; }
            public List<OrderItem> Items { get; set; } = new();
        }

        // ---------- CRUD for Orders (proxy to json-server /orders) ----------

        // GET: api/order
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders(CancellationToken ct)
        {
            var orders = await _http.GetFromJsonAsync<IEnumerable<Order>>($"{BaseUrl}/orders", ct);
            return Ok(orders);
        }

        // GET: api/order/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Order>> GetOrder(int id, CancellationToken ct)
        {
            var resp = await _http.GetAsync($"{BaseUrl}/orders/{id}", ct);
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
            resp.EnsureSuccessStatusCode();
            var order = await resp.Content.ReadFromJsonAsync<Order>(cancellationToken: ct);
            return Ok(order);
        }

        // POST: api/order
        // Creates an order. If Items are provided, it will also create orderItems and update TotalAmount.
        [HttpPost]
        public async Task<ActionResult<OrderWithItems>> CreateOrder([FromBody] CreateOrderDto dto, CancellationToken ct)
        {
            // 1) Create the order with initial TotalAmount (0 or sum of items)
            var total = dto.Items?.Sum(i => i.Subtotal) ?? 0m;
            var orderPayload = new Order
            {
                // With json-server, you can supply OrderId or let it assign (if you omit it).
                CustomerName = dto.CustomerName,
                OrderDate = dto.OrderDate,
                TotalAmount = total
            };

            var orderResp = await _http.PostAsJsonAsync($"{BaseUrl}/orders", orderPayload, ct);
            if (!orderResp.IsSuccessStatusCode)
                return StatusCode((int)orderResp.StatusCode, await orderResp.Content.ReadAsStringAsync(ct));
            var createdOrder = await orderResp.Content.ReadFromJsonAsync<Order>(cancellationToken: ct);
            if (createdOrder == null) return Problem("Failed to deserialize created order.");

            // 2) Create orderItems if provided
            var createdItems = new List<OrderItem>();
            if (dto.Items is not null && dto.Items.Count > 0)
            {
                foreach (var item in dto.Items)
                {
                    var itemPayload = new OrderItem
                    {
                        OrderId = createdOrder.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Subtotal = item.Subtotal
                    };
                    var itemResp = await _http.PostAsJsonAsync($"{BaseUrl}/orderItems", itemPayload, ct);
                    if (!itemResp.IsSuccessStatusCode)
                        return StatusCode((int)itemResp.StatusCode, await itemResp.Content.ReadAsStringAsync(ct));
                    var createdItem = await itemResp.Content.ReadFromJsonAsync<OrderItem>(cancellationToken: ct);
                    if (createdItem != null) createdItems.Add(createdItem);
                }

                // 3) Ensure TotalAmount = sum(orderItems)
                var sum = createdItems.Sum(i => i.Subtotal);
                if (sum != createdOrder.TotalAmount)
                {
                    createdOrder.TotalAmount = sum;
                    var putResp = await _http.PutAsJsonAsync($"{BaseUrl}/orders/{createdOrder.OrderId}", createdOrder, ct);
                    if (!putResp.IsSuccessStatusCode)
                        return StatusCode((int)putResp.StatusCode, await putResp.Content.ReadAsStringAsync(ct));
                }
            }

            var result = new OrderWithItems { Order = createdOrder, Items = createdItems };
            return CreatedAtAction(nameof(GetOrderWithItems), new { id = createdOrder.OrderId }, result);
        }

        // PUT: api/order/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] Order order, CancellationToken ct)
        {
            if (id != order.OrderId) return BadRequest("Route id and payload id must match.");
            var resp = await _http.PutAsJsonAsync($"{BaseUrl}/orders/{id}", order, ct);
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
            if (!resp.IsSuccessStatusCode) return StatusCode((int)resp.StatusCode, await resp.Content.ReadAsStringAsync(ct));
            return NoContent();
        }

        // PATCH: api/order/{id}
        [HttpPatch("{id:int}")]
        public async Task<ActionResult<Order>> PatchOrder(int id, [FromBody] UpdateOrderDto patch, CancellationToken ct)
        {
            var resp = await _http.PatchAsJsonAsync($"{BaseUrl}/orders/{id}", patch, ct);
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
            if (!resp.IsSuccessStatusCode) return StatusCode((int)resp.StatusCode, await resp.Content.ReadAsStringAsync(ct));
            var updated = await resp.Content.ReadFromJsonAsync<Order>(cancellationToken: ct);
            return Ok(updated);
        }

        // DELETE: api/order/{id}
        // Also deletes related orderItems to keep things tidy in json-server.
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOrder(int id, CancellationToken ct)
        {
            // Delete orderItems for this order
            var items = await _http.GetFromJsonAsync<List<OrderItem>>($"{BaseUrl}/orderItems?orderId={id}", ct) ?? new();
            foreach (var it in items)
            {
                var delItem = await _http.DeleteAsync($"{BaseUrl}/orderItems/{it.OrderItemId}", ct);
                if (!delItem.IsSuccessStatusCode)
                    return StatusCode((int)delItem.StatusCode, await delItem.Content.ReadAsStringAsync(ct));
            }

            // Delete the order
            var resp = await _http.DeleteAsync($"{BaseUrl}/orders/{id}", ct);
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
            if (!resp.IsSuccessStatusCode) return StatusCode((int)resp.StatusCode, await resp.Content.ReadAsStringAsync(ct));
            return NoContent();
        }

        // ---------- Convenience endpoints that combine /orders + /orderItems ----------

        // GET: api/order/{id}/with-items
        [HttpGet("{id:int}/with-items")]
        public async Task<ActionResult<OrderWithItems>> GetOrderWithItems(int id, CancellationToken ct)
        {
            // Get order
            var orderResp = await _http.GetAsync($"{BaseUrl}/orders/{id}", ct);
            if (orderResp.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
            orderResp.EnsureSuccessStatusCode();
            var order = await orderResp.Content.ReadFromJsonAsync<Order>(cancellationToken: ct);
            if (order == null) return NotFound();

            // Get items
            var items = await _http.GetFromJsonAsync<List<OrderItem>>($"{BaseUrl}/orderItems?orderId={id}", ct) ?? new();

            return Ok(new OrderWithItems { Order = order, Items = items });
        }

        // POST: api/order/{id}/items  (add items to existing order and update total)
        [HttpPost("{id:int}/items")]
        public async Task<ActionResult<OrderWithItems>> AddItemsToOrder(int id, [FromBody] List<OrderItemDto> items, CancellationToken ct)
        {
            // Ensure order exists
            var orderResp = await _http.GetAsync($"{BaseUrl}/orders/{id}", ct);
            if (orderResp.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
            orderResp.EnsureSuccessStatusCode();
            var order = await orderResp.Content.ReadFromJsonAsync<Order>(cancellationToken: ct);
            if (order == null) return NotFound();

            // Create items
            var created = new List<OrderItem>();
            foreach (var dto in items)
            {
                var payload = new OrderItem
                {
                    OrderId = id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    Subtotal = dto.Subtotal
                };
                var resp = await _http.PostAsJsonAsync($"{BaseUrl}/orderItems", payload, ct);
                if (!resp.IsSuccessStatusCode)
                    return StatusCode((int)resp.StatusCode, await resp.Content.ReadAsStringAsync(ct));
                var createdItem = await resp.Content.ReadFromJsonAsync<OrderItem>(cancellationToken: ct);
                if (createdItem != null) created.Add(createdItem);
            }

            // Recalculate total
            var allItems = await _http.GetFromJsonAsync<List<OrderItem>>($"{BaseUrl}/orderItems?orderId={id}", ct) ?? new();
            var sum = allItems.Sum(i => i.Subtotal);
            order.TotalAmount = sum;
            var putResp = await _http.PutAsJsonAsync($"{BaseUrl}/orders/{id}", order, ct);
            if (!putResp.IsSuccessStatusCode)
                return StatusCode((int)putResp.StatusCode, await putResp.Content.ReadAsStringAsync(ct));

            return Ok(new OrderWithItems { Order = order, Items = allItems });
        }
    }
}