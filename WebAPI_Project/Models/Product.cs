using System.ComponentModel.DataAnnotations;

namespace WebAPI_Project.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
