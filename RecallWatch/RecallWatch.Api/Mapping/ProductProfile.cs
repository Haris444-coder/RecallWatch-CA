using AutoMapper;
using RecallWatch.Api.DTOs.Products;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.Mapping
{
    // Configures mappings between Product entities and DTOs.
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // Entity to response DTO.
            CreateMap<Product, ProductReadDto>();

            // Create DTO to entity.
            CreateMap<ProductCreateDto, Product>()
                .ForMember(
                    dest => dest.ProductId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Recalls,
                    opt => opt.Ignore());

            // Update DTO to entity.
            CreateMap<ProductUpdateDto, Product>()
                .ForMember(
                    dest => dest.ProductId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Recalls,
                    opt => opt.Ignore());

            // Supports JSON Patch operations.
            CreateMap<Product, ProductUpdateDto>();
        }
    }
}