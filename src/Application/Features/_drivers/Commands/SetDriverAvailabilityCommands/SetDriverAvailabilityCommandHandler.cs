using Application.Builders;
using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.SetDriverAvailabilityCommands
{
    public class SetDriverAvailabilityCommandHandler : IRequestHandler<SetDriverAvailabilityCommand, Response<DriverDetailsResponse>>
    {
        private readonly IRepositoryAsync<Driver> _driverRepositoryAsync;

        public SetDriverAvailabilityCommandHandler(IRepositoryAsync<Driver> driverRepositoryAsync)
        {
            _driverRepositoryAsync = driverRepositoryAsync;
        }

        public async Task<Response<DriverDetailsResponse>> Handle(SetDriverAvailabilityCommand request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.Id);
            var driver = await _driverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<DriverDetailsResponse>.FailResponse(DriverEndpointMessages.NotFound);

            // Validación: solo conductores activos y aprobados pueden estar disponibles
            if (!driver.IsActive || !driver.IsApproved)
                return Response<DriverDetailsResponse>.FailResponse(DriverEndpointMessages.CannotBeAvailable);

            driver.SetAvailability(request.req.IsAvailability);

            await _driverRepositoryAsync.UpdateAsync(driver, cancellationToken);

            var dto = DriverDetailsResponseBuilder.FromEntity(driver);

            return Response<DriverDetailsResponse>.SuccessResponse(dto, DriverEndpointMessages.AvailabilityUpdated);
        }
    }

}
