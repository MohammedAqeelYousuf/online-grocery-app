using dotnetapp.Models;

namespace dotnetapp.Data
{
    public interface IStaticDataService
    {
        List<Product> GetAllProducts();
        List<Order> GetAllOrders();
        List<OrderItem> GetAllOrderItems();
        
        Product GetProductById(int id);
        Order GetOrderById(int id);
        OrderItem GetOrderItemById(int id);
        
        void AddProduct(Product product);
        void AddOrder(Order order);
        void AddOrderItem(OrderItem orderItem);
        
        void UpdateProduct(Product product);
        void UpdateOrder(Order order);
        void UpdateOrderItem(OrderItem orderItem);
        
        void DeleteProduct(int id);
        void DeleteOrder(int id);
        void DeleteOrderItem(int id);
    }
}
