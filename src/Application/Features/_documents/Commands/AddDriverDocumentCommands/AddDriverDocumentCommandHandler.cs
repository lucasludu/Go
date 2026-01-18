using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using MediatR;
using Models.Response._document;

namespace Application.Features._documents.Commands.AddDriverDocumentCommands
{
    public class AddDriverDocumentCommandHandler : IRequestHandler<AddDriverDocumentCommand, Response<DriverDocumentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddDriverDocumentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<DriverDocumentResponse>> Handle(AddDriverDocumentCommand request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.driverId);
            var driver = await _unitOfWork.DriverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<DriverDocumentResponse>.FailResponse(DriverEndpointMessages.NotFound);

            var document = new DriverDocument(
                    request.driverId,
                    request.request.Type,
                    request.request.Number,
                    request.request.ExpirationDate
                );
            //driver.Documents.Add(document);

            await _unitOfWork.DriverRepositoryAsync.UpdateAsync(driver, cancellationToken);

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
