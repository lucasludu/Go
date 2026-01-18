using Application.Wrappers;
using MediatR;
using Models.Request._driver;

namespace Application.Features._drivers.Commands.CreateDriverCommands
{
    public record CreateDriverCommand(CreateDriverRequest Request) : IRequest<Response<bool>>;
}
