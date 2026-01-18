using Application.Wrappers;
using MediatR;
using Models.Request._document;
using Models.Response._document;

namespace Application.Features._documents.Commands.UploadDriverDocumentCommands
{
    public record UpdateDriverDocumentCommand(Guid driverId, Guid documentId, UpdateDriverDocumentRequest request) : IRequest<Response<DriverDocumentResponse>>;

}
