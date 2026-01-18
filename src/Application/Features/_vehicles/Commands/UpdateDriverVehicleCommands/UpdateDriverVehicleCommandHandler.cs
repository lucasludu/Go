using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features._vehicles.Commands.UpdateDriverVehicleCommands
{
    public class UpdateDriverVehicleCommandHandler : IRequestHandler<UpdateDriverVehicleCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDriverVehicleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(UpdateDriverVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicle = await _unitOfWork.VehicleRepositoryAsync.GetByIdAsync(request.vehicleId, cancellationToken);

            if (vehicle == null)
                return Response<bool>.FailResponse("Vehicle not found");

            vehicle.UpdateVehicleDetails (
                request.request.Brand,
                request.request.Model,
                request.request.Year,
                request.request.Plate,
                request.request.Color
            );

            await _unitOfWork.VehicleRepositoryAsync.UpdateAsync(vehicle, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<bool>.SuccessResponse(true, "Vehicle updated successfully");
        }
    }
}
