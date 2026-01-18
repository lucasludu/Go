using Application.Wrappers;
using MediatR;
using Models.Request._driver;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.SetDriverAvailabilityCommands
{
    public record SetDriverAvailabilityCommand(Guid Id, DriverAvailabilityRequest req) : IRequest<Response<DriverDetailsResponse>>;
}
