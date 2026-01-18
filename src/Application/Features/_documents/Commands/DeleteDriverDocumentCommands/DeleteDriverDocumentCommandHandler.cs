using Application.Constants;
using Application.Interfaces;
using Application.Specifications._driverDocument;
using Application.Wrappers;
using MediatR;

namespace Application.Features._documents.Commands.DeleteDriverDocumentCommands
{
    public class DeleteDriverDocumentCommandHandler : IRequestHandler<DeleteDriverDocumentCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDriverDocumentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(DeleteDriverDocumentCommand request, CancellationToken cancellationToken)
        {
            var documentSpec = new GetDriverDocumentByIdSpecification(request.driverId, request.documentId);
            var document = await _unitOfWork.DriverDocumentRepositoryAsync.FirstOrDefaultAsync(documentSpec, cancellationToken);

            if (document == null)
                return Response<bool>.FailResponse(DriverEndpointMessages.NotFound);

            await _unitOfWork.DriverDocumentRepositoryAsync.DeleteAsync(document, cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, ApiMessages.DeleteSuccess());
        }
    }

}
