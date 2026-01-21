using System.ComponentModel.DataAnnotations;

namespace TechShop.API.DTOs
{
    public class ProductUpdateDto
    {
        // Güncelleme yaparken de ID'yi URL'den alıyoruz, Body'den değil.

        // [Required]
        public string Name { get; set; } = string.Empty;

        // [Range(1, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
