using AutoMapper;
using CorpTransportAPI.Application.Features.Drivers.DTOs;
using CorpTransportAPI.Application.Features.Trips.DTOs;
using CorpTransportAPI.Application.Features.Vehicles.DTOs;
using CorpTransportAPI.Domain.Entities;

namespace CorpTransportAPI.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Vehicle, VehicleDto>();
        CreateMap<Driver, DriverDto>()
            .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.FullName));
        CreateMap<Trip, TripDto>()
            .ForMember(d => d.VehicleRegistration, opt => opt.MapFrom(s => s.Vehicle != null ? s.Vehicle.RegistrationNumber : null))
            .ForMember(d => d.DriverName, opt => opt.MapFrom(s => s.Driver != null ? s.Driver.FullName : null));
    }
}
