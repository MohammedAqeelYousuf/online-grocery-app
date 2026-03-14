using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using online_grocery_api.Models;

namespace online_grocery_api.Services
{
    /// <summary>
    /// Service to read and write data to db.json file.
    /// Manages products, orders, and order items.
    /// </summary>
    public class DbJsonService
    {
        private readonly string _filePath;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public DbJsonService(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>
        /// Loads the entire database from db.json
        /// </summary>
        private DbData LoadDatabase()
        {
            if (!File.Exists(_filePath))
            {
                return new DbData { Products = new List<Product>(), Orders = new List<Order>(), OrderItems = new List<OrderItem>() };
            }

            try
            {
                var json = File.ReadAllText(_filePath);
                var data = JsonSerializer.Deserialize<DbData>(json, JsonOptions);
                return data ?? new DbData { Products = new List<Product>(), Orders = new List<Order>(), OrderItems = new List<OrderItem>() };
            }
            catch
            {
                return new DbData { Products = new List<Product>(), Orders = new List<Order>(), OrderItems = new List<OrderItem>() };
            }
        }

        /// <summary>
        /// Saves the entire database to db.json
        /// </summary>
        private void SaveDatabase(DbData data)
        {
            var json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(_filePath, json);
        }

        /// <summary>
        /// Gets all products from db.json
        /// </summary>
        public List<Product> GetProducts()
        {
            var db = LoadDatabase();
            return db.Products ?? new List<Product>();
        }

        /// <summary>
        /// Gets all orders from db.json
        /// </summary>
        public List<Order> GetOrders()
        {
            var db = LoadDatabase();
            return db.Orders ?? new List<Order>();
        }

        /// <summary>
        /// Gets a product by ID
        /// </summary>
        public Product? GetProductById(int productId)
        {
            var products = GetProducts();
            return products?.FirstOrDefault(p => p.ProductId == productId);
        }

        /// <summary>
        /// <summary>
        /// Updates a product in the database
        /// </summary>
        public void UpdateProduct(Product product)
        {
            var db = LoadDatabase();
            var existingProduct = db.Products?.FirstOrDefault(p => p.ProductId == product.ProductId);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Category = product.Category;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                SaveDatabase(db);
            }
        }

        /// <summary>
        /// Creates a new order and saves it to db.json
        /// </summary>
        public Order CreateOrder(Order order)
        {
            var db = LoadDatabase();

            // Generate new OrderId
            order.OrderId = (db.Orders?.Any() ?? false) ? db.Orders!.Max(o => o.OrderId) + 1 : 1;
            order.OrderDate = DateTime.Now;

            // Add order
            if (db.Orders == null)
                db.Orders = new List<Order>();
            db.Orders.Add(order);

            // Add order items
            if (order.OrderItems != null && order.OrderItems.Any())
            {
                if (db.OrderItems == null)
                    db.OrderItems = new List<OrderItem>();
                    
                int maxOrderItemId = (db.OrderItems.Any()) ? db.OrderItems.Max(oi => oi.OrderItemId) : 0;

                foreach (var item in order.OrderItems)
                {
                    item.OrderItemId = ++maxOrderItemId;
                    item.OrderId = order.OrderId;
                    db.OrderItems.Add(item);
                }
            }

            SaveDatabase(db);
            return order;
        }

        /// <summary>
        /// Adds a single order with items to the database
        /// </summary>
        public void AddOrder(Order order, List<OrderItem> items)
        {
            order.OrderItems = items;
            CreateOrder(order);
        }
    }

    /// <summary>
    /// Represents the structure of db.json
    /// </summary>
    public class DbData
    {
        [JsonPropertyName("Products")]
        public List<Product>? Products { get; set; }

        [JsonPropertyName("Orders")]
        public List<Order>? Orders { get; set; }

        [JsonPropertyName("OrderItems")]
        public List<OrderItem>? OrderItems { get; set; }
    }
}