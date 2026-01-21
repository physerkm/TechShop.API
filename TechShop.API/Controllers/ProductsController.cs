using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TechShop.API.DTOs;
using TechShop.API.Models;
using TechShop.API.Services;
using Microsoft.AspNetCore.Authorization;

namespace TechShop.API.Controllers
{
    // [Route]: Bu controller'a nasıl ulaşacağını belirler.
    // "api/[controller]" demek "api/Products" adresine git demektir.
    [Route("api/[controller]")]
    [ApiController] // Bu attribute, buranın bir API Controller olduğunu .NET'e söyler.
    [Authorize]
    public class ProductsController : ControllerBase
    {
        // Controller artık listeyi bilmez, servisi bilir.
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        private readonly IValidator<ProductCreateDto> _validator;

        // Constructor Injection
        // Uygulama başlarken Program.cs'de tanımladığımız servisi buraya otomatik getirir.
        public ProductsController(IProductService productService, IMapper mapper, IValidator<ProductCreateDto> validator)
        {
            _productService = productService;
            _mapper = mapper;
            _validator = validator;
        }

        // GET: api/Products
        // Tüm ürünleri listeleyen metod
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            // KASITLI HATA:
            // throw new Exception("Eyvah! Veritabanı kablosuna takıldım!");

            var products = await _productService.GetAllProductsAsync();
            // 200 OK koduyla birlikte listeyi dönüyoruz.
            return Ok(products);
        }

        // GET: api/Products/5
        // URL'den "id" parametresini alır.
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            // Listede bu ID'ye sahip ürünü arıyoruz (LINQ kullanıyoruz)
            var product = await _productService.GetProductByIdAsync(id);

            // Eğer ürün yoksa 404 Not Found hatası dönmeliyiz.
            if (product == null)
            {
                return NotFound($"ID'si {id} olan ürün bulunamadı.");
            }

            // Ürün varsa 200 OK ile ürünü dönüyoruz.
            return Ok(product);
        }

        // POST: api/Products
        // Body'den (Gövde) gelen veriyi alır.
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                // Eğer hata varsa, hataları listele ve 400 Bad Request dön.
                // ToDictionary metodu hataları { "Name": ["Hata1"], "Price": ["Hata2"] } formatına çevirir.
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }

            // Manuel Mapping (DTO -> Entity Dönüşümü)
            // Gelen kutuyu (DTO) açıp içindekiler gerçek veriye (Product) aktarıyoruz.
            var newProduct = _mapper.Map<Product>(request);

            var createdProduct = await _productService.CreateProductAsync(newProduct);

            // Başarılı kayıtlarda 201 Created dönmek standarttır.
            // Ayrıca oluşturulan kaynağın adresini de header'da döneriz.
            return CreatedAtAction(nameof(GetProduct), new { id = createdProduct.Id }, createdProduct);
        }

        // PUT: api/Products/5
        // Hem ID'yi (URL'den) hem de güncel veriyi (Body'den) alıyoruz.
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductUpdateDto request)
        {
            // ID kontrolü
            var existingProduct = await _productService.GetProductByIdAsync(id);
            if (existingProduct == null) return NotFound();

            // AutoMapper
            // "request nesnesindeki verileri al, existingProduct'ın üzerine yaz."
            // Bu yöntem update işlemleri için harikadır.
            _mapper.Map(request, existingProduct);

            await _productService.UpdateProductAsync(existingProduct);

            // Güncelleme işleminden sonra genelde veri dönülmez.
            // "204 No Content" (İçerik Yok ama işlem başarılı) standarttır.
            return NoContent();
        }

        // DELETE: api/Product/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            var existingProduct = await _productService.GetProductByIdAsync(id);
            if (existingProduct == null) return NotFound();

            await _productService.DeleteProductAsync(id);

            // Silme işleminden sonra da genelde 204 veya 200 dönülür.
            return NoContent();
        }
    }
}
