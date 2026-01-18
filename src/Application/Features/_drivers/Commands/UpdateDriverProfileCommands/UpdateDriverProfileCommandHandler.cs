using Application.Builders;
using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Commands.UpdateDriverProfileCommands
{
    public class UpdateDriverProfileCommandHandler : IRequestHandler<UpdateDriverProfileCommand, Response<DriverDetailsResponse>>
    {
        private readonly IRepositoryAsync<Driver> _driverRepository;

        public UpdateDriverProfileCommandHandler(IRepositoryAsync<Driver> driverRepository)
        {
            _driverRepository = driverRepository;
        }

        public async Task<Response<DriverDetailsResponse>> Handle(UpdateDriverProfileCommand request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.Id);
            var driver = await _driverRepository.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<DriverDetailsResponse>.FailResponse(DriverEndpointMessages.NotFound);

            driver.UpdateProfile(
                request.Request.fullName,
                request.Request.email,
                request.Request.phoneNumber
            );

            await _driverRepository.UpdateAsync(driver, cancellationToken);

            var dto = DriverDetailsResponseBuilder.FromEntity(driver);

            return Response<DriverDetailsResponse>.SuccessResponse(dto, DriverEndpointMessages.Updated);
        }
    }

}
