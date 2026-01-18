using Application.Wrappers;
using MediatR;

namespace Application.Features._trip.Commands.StartTripCommands
{
    public record StartTripCommand(Guid TripId) : IRequest<Response<bool>>;
}
