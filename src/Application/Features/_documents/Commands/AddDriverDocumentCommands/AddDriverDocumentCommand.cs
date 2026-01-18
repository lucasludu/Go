using Application.Wrappers;
using MediatR;
using Models.Request._document;
using Models.Response._document;

namespace Application.Features._documents.Commands.AddDriverDocumentCommands
{
    public record AddDriverDocumentCommand(Guid driverId, DriverDocumentRequest request) : IRequest<Response<DriverDocumentResponse>>;
}
