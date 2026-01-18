using Application.Wrappers;
using MediatR;
using Models.Request._vehicle;

namespace Application.Features._vehicles.Commands.AddVehicleToDriverCommands
{
    public record AddVehicleToDriverCommand(Guid driverId, VehicleRequest request) : IRequest<Response<Guid>>;
}
