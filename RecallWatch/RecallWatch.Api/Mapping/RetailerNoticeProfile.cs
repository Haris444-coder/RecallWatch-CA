using AutoMapper;
using RecallWatch.Api.DTOs.RetailerNotices;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.Mapping
{
    // Maps retailer notice entities and DTOs.
    public class RetailerNoticeProfile : Profile
    {
        public RetailerNoticeProfile()
        {
            CreateMap<RetailerNotice, RetailerNoticeReadDto>();

            CreateMap<RetailerNoticeCreateDto, RetailerNotice>()
                .ForMember(
                    dest => dest.NoticeId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.UpdatedAt,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Recall,
                    opt => opt.Ignore());

            CreateMap<RetailerNoticeUpdateDto, RetailerNotice>()
                .ForMember(
                    dest => dest.NoticeId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.UpdatedAt,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Recall,
                    opt => opt.Ignore());

            // Supports JSON Patch.
            CreateMap<RetailerNotice, RetailerNoticeUpdateDto>();
        }
    }
}