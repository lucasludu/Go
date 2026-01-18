using Application.Wrappers;
using MediatR;

namespace Application.Features._documents.Commands.DeleteDriverDocumentCommands
{
    public record DeleteDriverDocumentCommand(Guid driverId, Guid documentId) : IRequest<Response<bool>>;

}
