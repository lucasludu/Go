using AutoMapper;
using Domain.Entities;
using Domain.ValueObjects;
using Models.Response._trip;
using Models.Response._vehicle;

namespace Application.Mappings
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            CreateMap<Vehicle, VehicleResponse>()
                .ReverseMap();

            // 1. Mapeo de Value Object a DTO
            CreateMap<Location, TripLocationResponse>();

            // 2. Mapeo de Entity TripPoint a DTO
            CreateMap<TripPoint, TripPointResponse>();

            // 3. Mapeo Principal Trip -> TripResponse
            CreateMap<Trip, TripResponse>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString())) // Enum a String
                .ForMember(dest => dest.Route, opt => opt.MapFrom(src => src.TripPoints)); // Lista a Lista
        }
    }
}
