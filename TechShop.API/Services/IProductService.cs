using TechShop.API.Models;

namespace TechShop.API.Services
{
    public interface IProductService
    {
        // List<Product> yerine Task<List<Product>> oldu
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product); // void yerine Task
        Task DeleteProductAsync(int id); // void yerine Task
    }
}
