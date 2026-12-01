using System.Runtime.CompilerServices;

namespace WebAPI_Project.DTOs
{
    public class CreateProductDTO
    {
        [Required]
        [StringLength(maximumLength:500, MinimumLength=2)]
        public string Name { get; set; } = String.Empty;

        [Required]
        [MinLength(20)]
        public string Description { get; set; } = String.Empty;

        [Range(
        typeof(decimal),
        "0.01",
        "99999999.99",
        ErrorMessage = "السعر يجب أن يكون بين 0.01 و99999999.99.")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int? Quantity { get; set; }

        [Range(0, int.MaxValue)]
        public int? CategoryId { get; set; }
    }
}
