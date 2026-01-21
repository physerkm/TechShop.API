using AutoMapper;
using TechShop.API.Mappings;
using Microsoft.EntityFrameworkCore;
using TechShop.API.Data;
using TechShop.API.Services;
using FluentValidation;
using TechShop.API.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TechShop.API.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Log4Net Entegrasyonu
// Varsayýlan loglayýcýlarý (Console, Debug vs) temizle.
builder.Logging.ClearProviders();
// Log4Net'i ekle
builder.Logging.AddLog4Net("log4net.config");

// Add services to the container.
// Veritabaný Ayarý (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductService, ProductService>();

var mapperConfig = new MapperConfiguration(cfg =>
{
    // Hangi profilleri kullanacaðýmýzý buraya ekliyoruz.
    cfg.AddProfile(new MappingProfile());
});

// Mapper nesnesini oluþtur
IMapper mapper = mapperConfig.CreateMapper();

// Uygulamanýn genelinde kullanýlmak üzere Singleton olarak ekle
builder.Services.AddSingleton(mapper);

builder.Services.AddValidatorsFromAssemblyContaining<ProductCreateDtoValidator>();

// JWT Authentication Servisini Ekle.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("JwtSettings:SecretKey").Value!)),
            ValidateIssuer = false, // Þimdilik sunucu kontrolü yapma
            ValidateAudience = false // Þimdilik izleyici kontrolü yapma
        };
    });

// Standart ProblemDetails servisini ekle.
builder.Services.AddProblemDetails();

// Bizim yazdýðýmýz Handler'ý sisteme tanýt.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TechShop API", Version = "v1" });

    // Kilit ekranýný tanýmla.
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    // Kilit Gereksinimi Ekle.
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

var app = builder.Build();

// Hata yakalayýcýyý devreye al.
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
