using dotnetapp.Data;
using dotnetapp.Models;

namespace dotnetapp.Services
{
    public class ProductService : IProductService
    {
        private readonly IStaticDataService _dataService;

        public ProductService(IStaticDataService dataService)
        {
            _dataService = dataService;
        }

        public Task<List<Product>> GetAllProductsAsync()
        {
            return Task.FromResult(_dataService.GetAllProducts());
        }

        public Task<Product> GetProductByIdAsync(int id)
        {
            var product = _dataService.GetProductById(id);
            return Task.FromResult(product);
        }

        public Task<Product> CreateProductAsync(Product product)
        {
            _dataService.AddProduct(product);
            return Task.FromResult(product);
        }

        public Task<Product> UpdateProductAsync(int id, Product product)
        {
            var existingProduct = _dataService.GetProductById(id);
            if (existingProduct == null)
                return Task.FromResult<Product>(null);

            product.Id = id;
            _dataService.UpdateProduct(product);
            return Task.FromResult(product);
        }

        public Task<bool> DeleteProductAsync(int id)
        {
            var product = _dataService.GetProductById(id);
            if (product == null)
                return Task.FromResult(false);

            _dataService.DeleteProduct(id);
            return Task.FromResult(true);
        }

        public Task<List<Product>> SearchByCategroyAsync(string category)
        {
            var products = _dataService.GetAllProducts()
                .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return Task.FromResult(products);
        }
    }
}
