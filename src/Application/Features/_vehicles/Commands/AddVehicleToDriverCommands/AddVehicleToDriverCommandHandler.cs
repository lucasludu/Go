using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features._vehicles.Commands.AddVehicleToDriverCommands
{
    public class AddVehicleToDriverCommandHandler : IRequestHandler<AddVehicleToDriverCommand, Response<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddVehicleToDriverCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<Guid>> Handle(AddVehicleToDriverCommand request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.driverId);
            var driver = await _unitOfWork.DriverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<Guid>.FailResponse("Driver not found.");

            var newVehicle = new Vehicle(
                driver.Id,
                request.request.Brand,
                request.request.Model,
                request.request.Year,
                request.request.Plate,
                request.request.Color
            );

            driver.AddVehicle(newVehicle);

            await _unitOfWork.DriverRepositoryAsync.UpdateAsync(driver, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<Guid>.SuccessResponse(newVehicle.Id, "Vehicle added successfully");
        }
    }

}
