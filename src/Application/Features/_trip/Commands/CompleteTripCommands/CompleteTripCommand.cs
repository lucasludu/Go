using Application.Wrappers;
using MediatR;
using Models.Request._trip;

namespace Application.Features._trip.Commands.CompleteTripCommands
{
    public record CompleteTripCommand(CompleteTripRequest Request) : IRequest<Response<bool>>;
}
