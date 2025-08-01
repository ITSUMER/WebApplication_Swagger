namespace WebApplication1.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;  
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public Category Category { get; set; }
        public Size Size { get; set; }

        public Product() { }  

        public Product(string name, decimal price, int stock, Category category, Size size)
        {
            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
            Size = size;
        }
    }
}
