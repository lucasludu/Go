using Application.Wrappers;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Commands.VerifyDriverDocumentCommands
{
    public record VerifyDriverDocumentCommand(Guid driverId, Guid documentId) : IRequest<Response<DriverDocumentResponse>>;

}
