using MediatR;
using Models.Request._trip;
using ApiResponse = Application.Wrappers.Response<bool>;

namespace Application.Features._trip.Commands.AcceptTripCommands
{
    public record AcceptTripCommand(AcceptTripRequest request) : IRequest<ApiResponse>;  
}
