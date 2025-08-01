using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class OrderService
    {
        private List<Order> orders = new();
        private int nextOrderId = 1;

        public Order CreateOrder(Customer customer, List<OrderItem> items)
        {
            var order = new Order
            {
                Id = nextOrderId++,
                Customer = customer,
                Items = items
            };

            orders.Add(order);
            return order;
        }

        public List<Order> GetAllOrders()
        {
            return orders;
        }
    }
}
