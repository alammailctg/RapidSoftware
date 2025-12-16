using AutoMapper;
using RapidEFCoreProject.Features.DomainModel;
using RapidEFCoreProject.Features.ViewModels;

namespace RapidEFCoreProject.Features.AutoMappings
{
    public class SizeMasterMapping : Profile
    {
        public SizeMasterMapping()
        {
            CreateMap<SizeHistory, SizeHistoryView>();

            CreateMap<SizeMaster, SizeMasterView>()
                .ForMember(
                    dest => dest.LanguageName,
                    opt => opt.MapFrom(src => src.Language != null ? src.Language.Name : string.Empty)
                )
                .ForMember(
                    dest => dest.StatusTypeName,
                    opt => opt.MapFrom(src => src.StatusType != null ? src.StatusType.Name : string.Empty)
                )
                .ForMember(
                    dest => dest.SizeHistories,
                    opt => opt.MapFrom(src => src.SizeHistories)
                );
        }
    }
}
