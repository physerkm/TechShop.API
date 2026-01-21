using Microsoft.EntityFrameworkCore;
using TechShop.API.Models;

namespace TechShop.API.Data
{
    // DbContext sınıfından miras alıyoruz.
    public class AppDbContext : DbContext
    {
        // Constructor: Ayarları dışarıdan (Program.cs'den) alabilmek için.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { 
        }

        // Bu satır, "Products" adında bir veritabanı tablosu olacağını söyler.
        // Product sınıfındaki özellikler (Id, Name, Price) tablonun sütunları olacak.
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
