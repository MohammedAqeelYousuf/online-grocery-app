using dotnetapp.Data;
using dotnetapp.Models;

namespace dotnetapp.Services
{
    public class OrderService : IOrderService
    {
        private readonly IStaticDataService _dataService;

        public OrderService(IStaticDataService dataService)
        {
            _dataService = dataService;
        }

        public Task<List<Order>> GetAllOrdersAsync()
        {
            var orders = _dataService.GetAllOrders();
            foreach (var order in orders)
            {
                order.OrderItems = _dataService.GetAllOrderItems()
                    .Where(oi => oi.OrderId == order.Id)
                    .ToList();
            }
            return Task.FromResult(orders);
        }

        public Task<Order> GetOrderByIdAsync(int id)
        {
            var order = _dataService.GetOrderById(id);
            if (order != null)
            {
                order.OrderItems = _dataService.GetAllOrderItems()
                    .Where(oi => oi.OrderId == id)
                    .ToList();
            }
            return Task.FromResult(order);
        }

        public Task<Order> CreateOrderAsync(Order order)
        {
            order.OrderDate = DateTime.UtcNow;
            order.Status = "Pending";
            order.OrderItems = order.OrderItems ?? new List<OrderItem>();

            // Calculate total amount
            decimal totalAmount = 0;
            foreach (var item in order.OrderItems)
            {
                var product = _dataService.GetProductById(item.ProductId);
                if (product != null)
                {
                    // Check stock
                    if (product.StockQuantity < item.Quantity)
                    {
                        throw new Exception($"Insufficient stock for product {product.Name}");
                    }

                    item.Subtotal = product.Price * item.Quantity;
                    totalAmount += item.Subtotal;
                    product.StockQuantity -= item.Quantity;
                    _dataService.UpdateProduct(product);
                }
            }

            order.TotalAmount = totalAmount;
            _dataService.AddOrder(order);

            // Add order items
            foreach (var item in order.OrderItems)
            {
                item.OrderId = order.Id;
                _dataService.AddOrderItem(item);
            }

            return Task.FromResult(order);
        }

        public Task<Order> UpdateOrderAsync(int id, Order order)
        {
            var existingOrder = _dataService.GetOrderById(id);
            if (existingOrder == null)
                return Task.FromResult<Order>(null);

            order.Id = id;
            _dataService.UpdateOrder(order);
            return Task.FromResult(order);
        }

        public Task<bool> DeleteOrderAsync(int id)
        {
            var order = _dataService.GetOrderById(id);
            if (order == null)
                return Task.FromResult(false);

            _dataService.DeleteOrder(id);
            return Task.FromResult(true);
        }

        public Task<List<Order>> GetOrdersByCustomerAsync(string customerName)
        {
            var orders = _dataService.GetAllOrders()
                .Where(o => o.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var order in orders)
            {
                order.OrderItems = _dataService.GetAllOrderItems()
                    .Where(oi => oi.OrderId == order.Id)
                    .ToList();
            }

            return Task.FromResult(orders);
        }
    }
}
