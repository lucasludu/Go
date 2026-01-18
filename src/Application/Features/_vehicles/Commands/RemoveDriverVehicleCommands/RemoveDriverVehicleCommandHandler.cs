using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using MediatR;

namespace Application.Features._vehicles.Commands.RemoveDriverVehicleCommands
{
    public class RemoveDriverVehicleCommandHandler : IRequestHandler<RemoveDriverVehicleCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemoveDriverVehicleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(RemoveDriverVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicle = await _unitOfWork.VehicleRepositoryAsync.GetByIdAsync(request.vehicleId, cancellationToken);

            if (vehicle == null)
                return Response<bool>.FailResponse("Vehicle not found");

            var driverSpec = new DriverByIdSpec(vehicle.DriverId);
            var driver = await _unitOfWork.DriverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<bool>.FailResponse(DriverEndpointMessages.NotFound);

            driver.RemoveVehicle(vehicle);
            
            await _unitOfWork.DriverRepositoryAsync.UpdateAsync(driver, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<bool>.SuccessResponse(true, "Vehicle removed successfully");
        }
    }
}
