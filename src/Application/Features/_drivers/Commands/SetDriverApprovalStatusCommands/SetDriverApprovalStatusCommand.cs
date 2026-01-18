using Application.Wrappers;
using MediatR;
using Models.Request._driver;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.SetDriverApprovalStatusCommands
{
    public record SetDriverApprovalStatusCommand(Guid Id, DriverApprovalRequest req) : IRequest<Response<DriverDetailsResponse>>;
}
