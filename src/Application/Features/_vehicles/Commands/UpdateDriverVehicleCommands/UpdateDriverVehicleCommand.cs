using Application.Wrappers;
using MediatR;
using Models.Request._vehicle;

namespace Application.Features._vehicles.Commands.UpdateDriverVehicleCommands
{
    public record UpdateDriverVehicleCommand(Guid vehicleId, VehicleRequest request) : IRequest<Response<bool>>;
}
