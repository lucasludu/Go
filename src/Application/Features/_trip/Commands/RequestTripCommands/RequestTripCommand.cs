using Application.Wrappers;
using MediatR;
using Models.Request._trip;

namespace Application.Features._trip.Commands.RequestTripCommands
{
    public record RequestTripCommand(TripRequest Request) : IRequest<Response<Guid>>;
   
}
