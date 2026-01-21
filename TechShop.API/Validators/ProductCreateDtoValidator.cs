using FluentValidation;
using TechShop.API.DTOs;

namespace TechShop.API.Validators
{
    // AbstractValidator sınıfından miras alıyoruz ve hangi sınıfı kontrol edeceğimizi söylüyoruz.
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
        {
            // Kuralları Constructor içinde tanımlıyoruz.
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ürün adı boş geçilemez.")
                .NotNull().WithMessage("Ürün adı null olamaz.")
                .MaximumLength(200).WithMessage("Ürün adı 200 karakterden fazla olamaz.");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
        }
    }
}
