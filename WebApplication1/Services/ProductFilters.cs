using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class ProductFilters
    {
        public List<Product> GetProductsByCategory(List<Product> products, Category category)
        {
            return products.Where(p => p.Category == category).ToList();
        }

        public List<Product> GetProductsBySize(List<Product> products, Size size)
        {
            return products.Where(p => p.Size == size).ToList();
        }
    }
}
