using WebApplication1.Models;
using WebApplication1.Data.Inventory;

namespace WebApplication1.Services
{
    public class ProductService : IProductService
    {
        private List<Product> products;
        private int currentId;

        public ProductService()
        {
            products = InventoryData.Products;
            currentId = GetNextAvailableId(products);
        }

        public void AddProduct(string name, decimal price, int stock, Category category, Size size)
        {
            var product = new Product(name, price, stock, category, size)
            {
                Id = currentId++
            };
            products.Add(product);
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public Product? FindById(int id)
        {
            foreach (var product in products)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }
            return null;
        }

        public void UpdateStock(int productId, int quantity)
        {
            var product = FindById(productId);
            if (product != null)
            {
                product.Stock -= quantity;
            }
        }

        private int GetNextAvailableId(List<Product> products)
        {
            int lastUsedId = 0;
            foreach (var product in products)
            {
                if (product.Id > lastUsedId)
                {
                    lastUsedId = product.Id;
                }
            }
            return lastUsedId + 1;
        }
    }
}
