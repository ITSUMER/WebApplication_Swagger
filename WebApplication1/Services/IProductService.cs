

using WebApplication1.Models;
namespace WebApplication1.Services
    
{
    public interface IProductService
    {
        void AddProduct(string name, decimal price, int stock, Category category, Size size);
        List<Product> GetAllProducts();
        Product? FindById(int id);
        void UpdateStock(int productId, int quantity);
    }
}
