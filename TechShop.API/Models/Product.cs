namespace TechShop.API.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Boş gelmesini engellemek için varsayılan değer
        public decimal Price { get; set; }
    }
}
