using AutoMapper;
using HoloHold.Contracts.Models;
using HoloHold.Domain.Entities;

namespace HoloHold.API.MappingProfiles
{
    public class CardProfile : Profile
    {
        public CardProfile()
        {
            // Condition (enum) is mapped to text automatically, e.g. "NearMint".
            // ImageUrl is not in the database: the controller fills it via ITcgDexService.
            CreateMap<Card, CardDetailDto>()
                .ForMember(dto => dto.ImageUrl, opt => opt.Ignore());

            CreateMap<Card, CardSearchResultDto>()
                .ForMember(dto => dto.ImageUrl, opt => opt.Ignore());

            CreateMap<KeyValuePair<string, int>, SetDto>()
                .ForMember(dto => dto.SetName, opt => opt.MapFrom(s => s.Key))
                .ForMember(dto => dto.CardCount, opt => opt.MapFrom(s => s.Value));
        }
    }
}
