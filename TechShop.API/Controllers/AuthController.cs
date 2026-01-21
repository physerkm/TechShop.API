using Microsoft.AspNetCore.Mvc;
using TechShop.API.Data;
using TechShop.API.DTOs;
using TechShop.API.Models;
using BCrypt.Net;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace TechShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        // IConfiguration'ı appsettings.json'daki gizli anahtarı okumak için alıyoruz.
        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // KAYIT OLMA (REGISTER)
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto request)
        {
            // Şifreyi hash'le (Güvenlik)
            // Kullanıcının "123456" şifresini "$2a$11$Z..." gibi anlaşılmaz bir metne çevirir.
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Kullanıcıyı oluştur
            var user = new User
            {
                Username = request.Username,
                PasswordHash = passwordHash,
                Role = "Admin" // Şimdilik herkesi Admin yapalım test için :)
            };

            // Veritabanına kaydet
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Kullanıcı başarıyla oluşturuldu." });
        }

        // GİRİŞ YAPMA (LOGIN)  
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserDto request)
        {
            // Kullanıcıyı bul.
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null)
            {
                return BadRequest(new { message = "Kullanıcı bulunamadı." });
            }

            // Şifreyi kontrol et.
            // Veritabanındaki Hash ile girilen şifreyi karşılaştırır.
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return BadRequest(new { message = "Geçersiz şifre." });
            }

            // Token oluştur.
            string token = CreateToken(user);

            // Giriş başarılı
            return Ok(new { token = token });
        }

        // JWT TOKEN OLUŞTURUCU METOT (Yardımcı)
        private string CreateToken(User user)
        {
            // Token'ın içine gömülecek bilgiler (Claims)
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            // Gizli anahtarımızı getir.
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration.GetSection("JwtSettings:SecretKey").Value!));

            // İmzalama türünü seç (HmacSha512 algoritması kullanılır.)
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            // Token ayarları
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1), // Token 1 gün geçerli olacak
                signingCredentials: creds
            );

            // Token'ı string olarak yazdır.
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }
    }
}
