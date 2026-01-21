using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TechShop.API.Infrastructure
{
    // IExceptionHandler: .NET 8.0'ın yeni hata yakalama arayüzü.
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // Hatayı Logla (Konsola basar)
            _logger.LogError(exception, "Bir hata oluştu: {Message}", exception.Message);

            // Hataya göre Durum Kodu (Status Code) belirle.
            // Örneğin: Veri bulunamadıysa 404, diğer her şey için 500.
            var statusCode = exception switch
            {
                KeyNotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };

            // Kullanıcıya dönecek mesajı hazırla (ProblemDetails standardı)
            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = "Sunucu Hatası",
                Type = exception.GetType().Name,
                Detail = exception.Message // Canlı ortamda buraya "Bir hata oluştu" yazılır, detay gizlenir.
            };

            httpContext.Response.StatusCode = statusCode;

            // Cevabı JSON olarak yaz ve gönder.
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            // True dönmek: "Ben hatayı hallettim, başka kimse uğraşmasın" demektir.
            return true;
        }
    }
}
