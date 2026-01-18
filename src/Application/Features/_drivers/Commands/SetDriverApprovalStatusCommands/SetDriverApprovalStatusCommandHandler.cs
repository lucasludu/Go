using Application.Builders;
using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.SetDriverApprovalStatusCommands
{
    public record SetDriverApprovalStatusCommandHandler : IRequestHandler<SetDriverApprovalStatusCommand, Response<DriverDetailsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SetDriverApprovalStatusCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<DriverDetailsResponse>> Handle(SetDriverApprovalStatusCommand request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.Id);
            var driver = await _unitOfWork.DriverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<DriverDetailsResponse>.FailResponse(DriverEndpointMessages.NotFound);

            driver.SetApprovalStatus(request.req.IsApproval);

            await _unitOfWork.DriverRepositoryAsync.UpdateAsync(driver, cancellationToken);

            var dto = DriverDetailsResponseBuilder.FromEntity(driver);

            return Response<DriverDetailsResponse>.SuccessResponse(dto, DriverEndpointMessages.ApprovalUpdated);
        }
    }

}
