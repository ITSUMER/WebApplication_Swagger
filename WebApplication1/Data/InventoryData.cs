using WebApplication1.Models;

namespace WebApplication1.Data.Inventory
{
    public static class InventoryData
    {
        public static List<Product> Products = new()
        {
            new Product("Laptop", 110m, 11, Category.Clothing, Size.Medium) { Id = 1 },
            new Product("Smartphone", 120m, 12, Category.Furniture, Size.Large) { Id = 2 },
            new Product("T-Shirt", 130m, 13, Category.Books, Size.Small) { Id = 3 },
            new Product("Jeans", 140m, 14, Category.Groceries, Size.Medium) { Id = 4 },
            new Product("Bookshelf", 150m, 15, Category.Electronics, Size.Large) { Id = 5 },
            new Product("Notebook", 160m, 16, Category.Clothing, Size.Small) { Id = 6 },
            new Product("Desk", 170m, 17, Category.Furniture, Size.Medium) { Id = 7 },
            new Product("Chair", 180m, 18, Category.Books, Size.Large) { Id = 8 },
            new Product("Water Bottle", 190m, 19, Category.Groceries, Size.Small) { Id = 9 },
            new Product("Rice Bag", 200m, 20, Category.Electronics, Size.Medium) { Id = 10 },
            new Product("Headphones", 210m, 21, Category.Clothing, Size.Large) { Id = 11 },
            new Product("Sweater", 220m, 22, Category.Furniture, Size.Small) { Id = 12 },
            new Product("Table Lamp", 230m, 23, Category.Books, Size.Medium) { Id = 13 },
            new Product("Pen Pack", 240m, 24, Category.Groceries, Size.Large) { Id = 14 },
            new Product("Sofa", 250m, 25, Category.Electronics, Size.Small) { Id = 15 },
            new Product("Monitor", 260m, 26, Category.Clothing, Size.Medium) { Id = 16 },
            new Product("Shoes", 270m, 27, Category.Furniture, Size.Large) { Id = 17 },
            new Product("Milk", 280m, 28, Category.Books, Size.Small) { Id = 18 },
            new Product("Backpack", 290m, 29, Category.Groceries, Size.Medium) { Id = 19 },
            new Product("Wardrobe", 300m, 30, Category.Electronics, Size.Large) { Id = 20 },
            new Product("Textbook", 310m, 31, Category.Clothing, Size.Small) { Id = 21 },
            new Product("Keyboard", 320m, 32, Category.Furniture, Size.Medium) { Id = 22 },
            new Product("Cereal Box", 330m, 33, Category.Books, Size.Large) { Id = 23 },
            new Product("Jacket", 340m, 34, Category.Groceries, Size.Small) { Id = 24 },
            new Product("TV", 350m, 35, Category.Electronics, Size.Medium) { Id = 25 },
            new Product("Mouse", 360m, 36, Category.Clothing, Size.Large) { Id = 26 },
            new Product("Curtains", 370m, 37, Category.Furniture, Size.Small) { Id = 27 },
            new Product("Cooking Oil", 380m, 38, Category.Books, Size.Medium) { Id = 28 },
            new Product("Tablet", 390m, 39, Category.Groceries, Size.Large) { Id = 29 },
            new Product("Book Set", 400m, 40, Category.Electronics, Size.Small) { Id = 30 },
            new Product("Heater", 410m, 41, Category.Clothing, Size.Medium) { Id = 31 },
            new Product("Blender", 420m, 42, Category.Furniture, Size.Large) { Id = 32 },
            new Product("Water Jug", 430m, 43, Category.Books, Size.Small) { Id = 33 },
            new Product("Yoga Mat", 440m, 44, Category.Groceries, Size.Medium) { Id = 34 },
            new Product("Bed Sheet", 450m, 45, Category.Electronics, Size.Large) { Id = 35 },
            new Product("Reading Light", 460m, 46, Category.Clothing, Size.Small) { Id = 36 }
        };

        public static List<Customer> Customers = new()
        {
            new Customer { Id = 1, Name = "Umer", Contact = "03001234567" },
            new Customer { Id = 2, Name = "Sara", Contact = "03123456789" },
            new Customer { Id = 3, Name = "Usman", Contact = "03219876543" },
            new Customer { Id = 4, Name = "Hira", Contact = "03007894561" },
            new Customer { Id = 5, Name = "Bilal", Contact = "03451239876" },
            new Customer { Id = 6, Name = "Zainab", Contact = "03335678901" },
            new Customer { Id = 7, Name = "Ahmed", Contact = "03015678432" },
            new Customer { Id = 8, Name = "Ayesha", Contact = "03124561234" },
            new Customer { Id = 9, Name = "Hamza", Contact = "03218903456" },
            new Customer { Id = 10, Name = "Fatima", Contact = "03451231234" },
            new Customer { Id = 11, Name = "Bakhtwar", Contact = "03331234567" },
            new Customer { Id = 12, Name = "Mehwish", Contact = "03457894567" },
            new Customer { Id = 13, Name = "Danish", Contact = "03567891234" },
            new Customer { Id = 14, Name = "Fariha", Contact = "03678903456" },
            new Customer { Id = 15, Name = "Imran", Contact = "03789012345" }
        };
    }
}
