using Application.Interfaces;
using Application.Specifications._driverDocument;
using Application.Wrappers;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Queries.GetDriverDocumentsQueries
{
    public class GetDriverDocumentsQueryHandler : IRequestHandler<GetDriverDocumentsQuery, Response<List<DriverDocumentResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDriverDocumentsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<List<DriverDocumentResponse>>> Handle(GetDriverDocumentsQuery request, CancellationToken cancellationToken)
        {
            var documentSpec = new GetDriverDocumentByDriverIdSpec(request.Id);
            var documents = await _unitOfWork.DriverDocumentRepositoryAsync.ListAsync(documentSpec, cancellationToken);

            if (documents == null)
                return Response<List<DriverDocumentResponse>>.FailResponse("No documents found for the specified driver.");

            var docs = documents.Select(doc => new DriverDocumentResponse
            {
                Type = doc.Type.ToString(),
                Number = doc.Number,
                IsVerified = doc.IsVerified,
            }).ToList();

            return Response<List<DriverDocumentResponse>>.SuccessResponse(docs);
        }
    }

}
