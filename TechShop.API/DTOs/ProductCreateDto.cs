using System.ComponentModel.DataAnnotations;

namespace TechShop.API.DTOs
{
    public class ProductCreateDto
    {
        // ID yok! Çünkü ID'yi kullanıcı belirleyemez.

        // [Required(ErrorMessage = "Ürün adı zorunludur.")] // Basit bir doğrulama kuralı
        public string Name { get; set; } = string.Empty;

        // [Range(1, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        public decimal Price { get; set; }
    }
}
