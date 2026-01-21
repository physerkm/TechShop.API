using AutoMapper;
using TechShop.API.Models;
using TechShop.API.DTOs;

namespace TechShop.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // CreateMap<Source, Destination>();
            // ReverseMap: İki yönlü dönüşüm sağlar (DTO -> Product ve Product -> DTO)

            // Ürün oluştururken: ProductCreateDTO -> Product
            CreateMap<ProductCreateDto, Product>();

            // Ürün güncellerken: ProductUpdateDTO -> Product
            CreateMap<ProductUpdateDto, Product>();

            // İleride Product -> ProductReadDto yaparsak buraya ekleyeceğiz.
        }
    }
}
