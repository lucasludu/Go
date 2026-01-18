using Application.Wrappers;
using MediatR;

namespace Application.Features._drivers.Commands.DeactivateDriverCommands
{
    public record DeactivateDriverCommand(Guid id) : IRequest<Response<bool>>;
}
