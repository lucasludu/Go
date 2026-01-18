using Application.Builders;
using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.UpdateDriverLocationCommands
{
    public class UpdateDriverLocationCommandHandler : IRequestHandler<UpdateDriverLocationCommand, Response<DriverDetailsResponse>>
    {
        private readonly IRepositoryAsync<Driver> _driverRepositoryAsync;

        public UpdateDriverLocationCommandHandler(IRepositoryAsync<Driver> driverRepositoryAsync)
        {
            _driverRepositoryAsync = driverRepositoryAsync;
        }

        public async Task<Response<DriverDetailsResponse>> Handle(UpdateDriverLocationCommand request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.id);
            var driver = await _driverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<DriverDetailsResponse>.FailResponse(DriverEndpointMessages.NotFound);

            try
            {
                var location = new Location(request.request.Latitude, request.request.Longitude, request.request.Address);

                driver.UpdateLocation(location, request.request.IsAvailable);

                await _driverRepositoryAsync.UpdateAsync(driver, cancellationToken);

                var dto = DriverDetailsResponseBuilder.FromEntity(driver);

                return Response<DriverDetailsResponse>.SuccessResponse(dto, DriverEndpointMessages.LocationUpdated);
            }
            catch (Exception ex)
            {
                return Response<DriverDetailsResponse>.FailResponse(ex.Message);
            }
        }
    }

}
