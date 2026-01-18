using Application.Wrappers;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Queries.GetDriverDocumentByIdQueries
{
    public record GetDriverDocumentByIdQuery(Guid driverId, Guid documentId) : IRequest<Response<DriverDocumentResponse>>;
}
