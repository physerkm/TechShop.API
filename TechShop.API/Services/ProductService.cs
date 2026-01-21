using Microsoft.EntityFrameworkCore;
using TechShop.API.Data;
using TechShop.API.Models;

namespace TechShop.API.Services
{
    // IProductService'den miras alıyoruz (Implemente ediyoruz)
    public class ProductService : IProductService
    {
        // Artık List yerine DbContext kullanacağız.
        private readonly AppDbContext _context;

        // Constructor Injection: Veritabanı bağlantısını buraya alıyoruz.
        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            // Veritabanındaki "Products" tablosunu listeye çevirip getirir.
            // SQL karşılığı: SELECT * FROM Products
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            // ID'ye göre arama yapar.
            // SQL karşılığı: SELECT * FROM Products WHERE Id = @id
            return await _context.Products.FindAsync(id);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            // Veritabanına ekle (Henüz kaydetmedi, sadece hafızada işaretledi)
            _context.Products.Add(product);

            // Değişiklikleri veritabanına uygula (commit)
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task UpdateProductAsync(Product product)
        {
            // Güncellenecek ürünü bul.
            var existingProduct = await _context.Products.FindAsync(product.Id);

            if (existingProduct != null)
            {
                // Değerleri güncelle.
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;

                // Kaydet.
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // Silinmek üzere işaretle.
                _context.Products.Remove(product);

                // Kaydet.
                await _context.SaveChangesAsync();
            }
        }
    }
}

// _context.Products: Veritabanındaki tablomuz.
// SaveChanges(): Bu çok önemlidir. Bunu çağırmazsan veriler hafızada kalır, veritabanına yazılmaz. Bir nevi Word dosyasındaki "Kaydet" butonu gibidir.

