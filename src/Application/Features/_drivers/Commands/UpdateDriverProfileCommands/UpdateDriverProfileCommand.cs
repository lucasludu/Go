using Application.Wrappers;
using MediatR;
using Models.Request._driver;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.UpdateDriverProfileCommands
{
    public record UpdateDriverProfileCommand(Guid Id, UpdateDriverRequest Request) : IRequest<Response<DriverDetailsResponse>>;
}
