namespace WebApplication1.Models
{
    public class OrderItem
    {
        public Product Product { get; set; } = new Product();  
        public int Quantity { get; set; }

        public decimal GetTotal()
        {
            return Product.Price * Quantity;
        }
    }
}
