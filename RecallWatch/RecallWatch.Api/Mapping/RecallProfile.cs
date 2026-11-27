using AutoMapper;
using RecallWatch.Api.DTOs.Recalls;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.Mapping
{
    // Configures automatic mapping between Recall entities and DTOs.
    public class RecallProfile : Profile
    {
        public RecallProfile()
        {
            // Converts a database entity into an API response DTO.
            CreateMap<Recall, RecallReadDto>()
                .ForMember(
                    destination => destination.ProductName,
                    options => options.MapFrom(
                        source => source.Product != null
                            ? source.Product.Name
                            : string.Empty));

            // Converts POST request data into a new Recall entity.
            CreateMap<RecallCreateDto, Recall>()
                .ForMember(
                    destination => destination.RecallId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Product,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.RetailerNotices,
                    options => options.Ignore());

            // Converts an existing Recall into an update DTO.
            // This is required when applying JSON Patch documents.
            CreateMap<Recall, RecallUpdateDto>();

            // Maps validated update information back to the entity.
            CreateMap<RecallUpdateDto, Recall>()
                .ForMember(
                    destination => destination.RecallId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Product,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.RetailerNotices,
                    options => options.Ignore());
        }
    }
}