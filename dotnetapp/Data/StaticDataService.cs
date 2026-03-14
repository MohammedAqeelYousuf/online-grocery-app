using dotnetapp.Models;

namespace dotnetapp.Data
{
    public class StaticDataService : IStaticDataService
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Apple", Category = "Fruits", Price = 1.50m, StockQuantity = 100, ImageUrl = "/images/apple.jpg" },
            new Product { Id = 2, Name = "Milk", Category = "Dairy", Price = 2.99m, StockQuantity = 50, ImageUrl = "/images/milk.jpg" },
            new Product { Id = 3, Name = "Bread", Category = "Bakery", Price = 2.50m, StockQuantity = 75, ImageUrl = "/images/bread.jpg" },
            new Product { Id = 4, Name = "Chicken Breast", Category = "Meat", Price = 8.99m, StockQuantity = 40, ImageUrl = "/images/chicken.jpg" },
            new Product { Id = 5, Name = "Broccoli", Category = "Vegetables", Price = 2.25m, StockQuantity = 60, ImageUrl = "/images/broccoli.jpg" },
            new Product { Id = 6, Name = "Orange Juice", Category = "Beverages", Price = 3.50m, StockQuantity = 80, ImageUrl = "/images/orange-juice.jpg" }
        };

        private static List<Order> _orders = new List<Order>
        {
            new Order 
            { 
                Id = 1, 
                CustomerName = "John Doe", 
                OrderDate = DateTime.UtcNow.AddDays(-5), 
                TotalAmount = 50.00m, 
                Status = "Completed",
                OrderItems = new List<OrderItem>()
            },
            new Order 
            { 
                Id = 2, 
                CustomerName = "Jane Smith", 
                OrderDate = DateTime.UtcNow.AddDays(-2), 
                TotalAmount = 35.50m, 
                Status = "Pending",
                OrderItems = new List<OrderItem>()
            }
        };

        private static List<OrderItem> _orderItems = new List<OrderItem>
        {
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 5, Subtotal = 7.50m },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 2, Subtotal = 5.98m },
            new OrderItem { Id = 3, OrderId = 2, ProductId = 3, Quantity = 3, Subtotal = 7.50m }
        };

        private static int _nextProductId = 7;
        private static int _nextOrderId = 3;
        private static int _nextOrderItemId = 4;

        public List<Product> GetAllProducts()
        {
            return _products.OrderBy(p => p.Id).ToList();
        }

        public List<Order> GetAllOrders()
        {
            return _orders.OrderBy(o => o.Id).ToList();
        }

        public List<OrderItem> GetAllOrderItems()
        {
            return _orderItems.OrderBy(oi => oi.Id).ToList();
        }

        public Product GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public Order GetOrderById(int id)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }

        public OrderItem GetOrderItemById(int id)
        {
            return _orderItems.FirstOrDefault(oi => oi.Id == id);
        }

        public void AddProduct(Product product)
        {
            product.Id = _nextProductId++;
            _products.Add(product);
        }

        public void AddOrder(Order order)
        {
            order.Id = _nextOrderId++;
            order.OrderDate = DateTime.UtcNow;
            _orders.Add(order);
        }

        public void AddOrderItem(OrderItem orderItem)
        {
            orderItem.Id = _nextOrderItemId++;
            _orderItems.Add(orderItem);
        }

        public void UpdateProduct(Product product)
        {
            var existingProduct = GetProductById(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Category = product.Category;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.ImageUrl = product.ImageUrl;
            }
        }

        public void UpdateOrder(Order order)
        {
            var existingOrder = GetOrderById(order.Id);
            if (existingOrder != null)
            {
                existingOrder.CustomerName = order.CustomerName;
                existingOrder.TotalAmount = order.TotalAmount;
                existingOrder.Status = order.Status;
            }
        }

        public void UpdateOrderItem(OrderItem orderItem)
        {
            var existingItem = GetOrderItemById(orderItem.Id);
            if (existingItem != null)
            {
                existingItem.OrderId = orderItem.OrderId;
                existingItem.ProductId = orderItem.ProductId;
                existingItem.Quantity = orderItem.Quantity;
                existingItem.Subtotal = orderItem.Subtotal;
            }
        }

        public void DeleteProduct(int id)
        {
            var product = GetProductById(id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

        public void DeleteOrder(int id)
        {
            var order = GetOrderById(id);
            if (order != null)
            {
                _orders.Remove(order);
                var itemsToRemove = _orderItems.Where(oi => oi.OrderId == id).ToList();
                foreach (var item in itemsToRemove)
                {
                    _orderItems.Remove(item);
                }
            }
        }

        public void DeleteOrderItem(int id)
        {
            var orderItem = GetOrderItemById(id);
            if (orderItem != null)
            {
                _orderItems.Remove(orderItem);
            }
        }
    }
}
