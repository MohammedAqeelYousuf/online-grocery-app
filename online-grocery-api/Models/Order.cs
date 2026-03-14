using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace online_grocery_api.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public string? CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItem>? OrderItems { get; set; } = new List<OrderItem>();
    }
}