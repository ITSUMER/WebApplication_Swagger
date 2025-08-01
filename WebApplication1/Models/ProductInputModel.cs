using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ProductInputModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;  

        [Range(1, 100000)]
        public decimal Price { get; set; }

        [Range(1, 1000)]
        public int Stock { get; set; }

        [Required]
        public Category Category { get; set; }

        [Required]
        public Size Size { get; set; }
    }
}
