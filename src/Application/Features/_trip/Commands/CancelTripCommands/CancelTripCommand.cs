using Application.Wrappers;
using MediatR;

namespace Application.Features._trip.Commands.CancelTripCommands
{
    public record CancelTripCommand(Guid TripId) : IRequest<Response<bool>>;
}
