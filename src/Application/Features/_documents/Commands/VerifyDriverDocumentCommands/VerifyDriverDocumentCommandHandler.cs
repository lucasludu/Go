using Application.Constants;
using Application.Interfaces;
using Application.Specifications._driverDocument;
using Application.Wrappers;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Commands.VerifyDriverDocumentCommands
{
    public record VerifyDriverDocumentCommandHandler : IRequestHandler<VerifyDriverDocumentCommand, Response<DriverDocumentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public VerifyDriverDocumentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<DriverDocumentResponse>> Handle(VerifyDriverDocumentCommand request, CancellationToken cancellationToken)
        {
            var documentSpec = new GetDriverDocumentByIdSpecification(request.driverId, request.documentId);
            var document = await _unitOfWork.DriverDocumentRepositoryAsync.FirstOrDefaultAsync(documentSpec, cancellationToken);

            if (document == null)
                return Response<DriverDocumentResponse>.FailResponse(DriverEndpointMessages.NotFound);

            if (string.IsNullOrWhiteSpace(document.Number))
                return Response<DriverDocumentResponse>.FailResponse("El documento no tiene número válido.");

            if (document.ExpirationDate <= DateTime.UtcNow)
                return Response<DriverDocumentResponse>.FailResponse("El documento está vencido.");

            document.Verify();

            await _unitOfWork.DriverDocumentRepositoryAsync.UpdateAsync(document, cancellationToken);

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
