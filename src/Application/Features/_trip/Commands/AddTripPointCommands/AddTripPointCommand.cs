using Application.Wrappers;
using MediatR;
using Models.Request._trip;

namespace Application.Features._trip.Commands.AddTripPointCommands
{
    public record AddTripPointCommand(AddTripRequest request) : IRequest<Response<bool>>;
}
