using AutoMapper;
using HoloHold.Contracts.Models;
using HoloHold.Domain.Entities;

namespace HoloHold.API.MappingProfiles
{
    public class ReservationProfile : Profile
    {
        public ReservationProfile()
        {
            CreateMap<Reservation, ReservationDto>()
                .ForMember(dto => dto.Name, opt => opt.MapFrom(r =>
                    r.Customer != null ? r.Customer.FirstName + " " + r.Customer.LastName : r.GuestName))
                .ForMember(dto => dto.Lines, opt => opt.MapFrom(r => r.CardReservations))
                .ForMember(dto => dto.TotalPrice, opt => opt.MapFrom(r =>
                    Math.Round(r.CardReservations.Sum(cr => cr.Quantity * cr.PriceAtReservation)
                        * (1 - r.DiscountPercentage / 100), 2)));

            // CardName and CardCondition are flattened from Card.
            // The image is not in the database: the controller fills it via ITcgDexService.
            CreateMap<CardReservation, ReservationLineDto>()
                .ForMember(dto => dto.CardImageUrl, opt => opt.Ignore());
        }
    }
}
