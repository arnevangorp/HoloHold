using AutoMapper;
using HoloHold.Contracts.Models;
using HoloHold.Domain.Entities;

namespace HoloHold.API.MappingProfiles
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Customer, CustomerDto>();
            CreateMap<CreateCustomerDto, Customer>();
        }
    }
}
