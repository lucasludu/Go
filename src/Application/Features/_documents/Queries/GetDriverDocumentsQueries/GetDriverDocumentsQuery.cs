using Application.Wrappers;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Queries.GetDriverDocumentsQueries
{
    public record GetDriverDocumentsQuery(Guid Id) : IRequest<Response<List<DriverDocumentResponse>>>;
}