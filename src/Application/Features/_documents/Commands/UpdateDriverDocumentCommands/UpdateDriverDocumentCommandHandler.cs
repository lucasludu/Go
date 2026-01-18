using Application.Constants;
using Application.Features._documents.Commands.UploadDriverDocumentCommands;
using Application.Interfaces;
using Application.Specifications._driverDocument;
using Application.Wrappers;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Commands.UpdateDriverDocumentCommands
{
    public class UpdateDriverDocumentCommandHandler : IRequestHandler<UpdateDriverDocumentCommand, Response<DriverDocumentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDriverDocumentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<Response<DriverDocumentResponse>> Handle(UpdateDriverDocumentCommand request, CancellationToken cancellationToken)
        {
            var documentSpec = new GetDriverDocumentByIdSpecification(request.driverId, request.documentId);
            var document = await _unitOfWork.DriverDocumentRepositoryAsync.FirstOrDefaultAsync(documentSpec, cancellationToken);

            if (document == null)
                return Response<DriverDocumentResponse>.FailResponse(DriverEndpointMessages.NotFound);

            // Actualización de campos
            document.UpdateDocumentDetails(
                request.request.Type,
                request.request.Number,
                request.request.ExpirationDate
            );

            await _unitOfWork.DriverDocumentRepositoryAsync.UpdateAsync(document, cancellationToken);
            await _unitOfWork.SaveChangesAsync();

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
