using Application.Wrappers;
using MediatR;
using Models.Request._driver;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.UpdateDriverLocationCommands
{
    public record UpdateDriverLocationCommand(Guid id, UpdateDriverLocationRequest request) : IRequest<Response<DriverDetailsResponse>>;
}
