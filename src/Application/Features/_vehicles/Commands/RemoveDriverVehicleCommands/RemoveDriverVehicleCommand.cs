using Application.Wrappers;
using MediatR;

namespace Application.Features._vehicles.Commands.RemoveDriverVehicleCommands
{
    public record RemoveDriverVehicleCommand(Guid vehicleId) : IRequest<Response<bool>>;
}
