namespace WebApplication1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = new Customer();  
        public List<OrderItem> Items { get; set; } = new();

        public decimal GetTotalAmount()
        {
            return Items.Sum(item => item.GetTotal());
        }
    }
}
