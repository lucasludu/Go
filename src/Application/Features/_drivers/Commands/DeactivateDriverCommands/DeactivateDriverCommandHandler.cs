using Application.Builders;
using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features._drivers.Commands.DeactivateDriverCommands
{
    public class DeactivateDriverCommandHandler : IRequestHandler<DeactivateDriverCommand, Response<bool>>
    {
        private readonly IRepositoryAsync<Driver> _driverRepositoryAsync;

        public DeactivateDriverCommandHandler(IRepositoryAsync<Driver> driverRepositoryAsync)
        {
            _driverRepositoryAsync = driverRepositoryAsync;
        }

        public async Task<Response<bool>> Handle(DeactivateDriverCommand request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.id);
            var driver = await _driverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<bool>.FailResponse(DriverEndpointMessages.NotFound);// Baja lógica

            driver.Deactivate();

            await _driverRepositoryAsync.UpdateAsync(driver, cancellationToken);

            var dto = DriverDetailsResponseBuilder.FromEntity(driver);

            return Response<bool>.SuccessResponse(true, DriverEndpointMessages.Deactivated);
        }
    }

}
