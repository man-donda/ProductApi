using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Range(1, 100000)]
        [Required]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        public int Quantity { get; set; }
    }
}
