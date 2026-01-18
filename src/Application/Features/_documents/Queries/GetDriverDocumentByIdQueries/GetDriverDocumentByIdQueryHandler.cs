using Application.Interfaces;
using Application.Specifications._driverDocument;
using Application.Wrappers;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Queries.GetDriverDocumentByIdQueries
{
    public class GetDriverDocumentByIdQueryHandler : IRequestHandler<GetDriverDocumentByIdQuery, Response<DriverDocumentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDriverDocumentByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<DriverDocumentResponse>> Handle(GetDriverDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            var documentSpec = new GetDriverDocumentByIdSpecification(request.driverId, request.documentId);
            var document = await _unitOfWork.DriverDocumentRepositoryAsync.FirstOrDefaultAsync(documentSpec, cancellationToken);

            if (document == null)
                return Response<DriverDocumentResponse>.FailResponse("Driver document not found.");

            var doc = new DriverDocumentResponse
            {
                Type = document.Type.ToString(),
                Number = document.Number,
                IsVerified = document.IsVerified,
            };

            return Response<DriverDocumentResponse>.SuccessResponse(doc);
        }
    }

}
