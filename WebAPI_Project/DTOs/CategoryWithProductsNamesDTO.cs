namespace WebAPI_Project.DTOs
{
    public class CategoryWithProductsNamesDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> ProductsNames { get; set; } = new List<string>();
    }
}
