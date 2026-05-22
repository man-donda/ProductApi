using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models
{
    public class Product
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Required]
        [Range(1, 100000)]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        public int Quantity { get; set; }
    }
}