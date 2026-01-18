using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using MediatR;
using Models.Request._document;
using Models.Request._vehicle;

namespace Application.Features._drivers.Commands.CreateDriverCommands
{
    public class CreateDriverCommandHandler : IRequestHandler<CreateDriverCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateDriverCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(CreateDriverCommand request, CancellationToken cancellationToken)
        {
            var req = request.Request;

            // 1. Validaciones
            if (await DriverExistsAsync(req.Driver.Email, req.Driver.PhoneNumber, cancellationToken))
            {
                return Response<bool>.FailResponse("Driver already exists");
            }

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // A. Crear el Aggregate Root
                var newDriver = new Driver(
                    Guid.NewGuid(),
                    req.Driver.FullName,
                    req.Driver.Email,
                    req.Driver.PhoneNumber
                );

                // B. Agregar Hijos (Usando métodos privados)
                AddDocumentsToDriver(newDriver, req.Documents);
                AddVehiclesToDriver(newDriver, req.Vehicles);

                // C. Guardar Todo (Solo hace falta un AddAsync para el padre)
                await _unitOfWork.DriverRepositoryAsync.AddAsync(newDriver, cancellationToken);

            });
            return Response<bool>.SuccessResponse(true, ApiMessages.CreatedSuccess());

        }



        // --- MÉTODOS PRIVADOS (Clean Code) ---

        private async Task<bool> DriverExistsAsync(string email, string phone, CancellationToken token)
        {
            var driverSpec = new DriverByEmailOrPhoneNumberSpec(email, phone);
            var existingDriver = await _unitOfWork.DriverRepositoryAsync.FirstOrDefaultAsync(driverSpec, token);
            return existingDriver != null;
        }

        private void AddDocumentsToDriver(Driver driver, List<DriverDocumentRequest> documents)
        {
            foreach (var doc in documents)
            {
                var newDoc = new DriverDocument(
                    driver.Id,
                    doc.Type,
                    doc.Number,
                    doc.ExpirationDate
                );
                driver.AddDocument(newDoc);
            }
        }

        private void AddVehiclesToDriver(Driver driver, List<VehicleRequest> vehicles)
        {
            foreach (var vh in vehicles)
            {
                var newVh = new Vehicle(
                    driver.Id,
                    vh.Brand,
                    vh.Model,
                    vh.Year,
                    vh.Plate,
                    vh.Color
                );
                driver.AddVehicle(newVh);
            }
        }


    }

}
