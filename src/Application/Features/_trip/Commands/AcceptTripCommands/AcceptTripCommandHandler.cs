using Application.DTOs.Messages;
using Application.Interfaces;
using MassTransit;
using MediatR;

using ApiResponse = Application.Wrappers.Response<bool>;

namespace Application.Features._trip.Commands.AcceptTripCommands
{
    public class AcceptTripCommandHandler : IRequestHandler<AcceptTripCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;

        public AcceptTripCommandHandler(IUnitOfWork unitOfWork, IPublishEndpoint publishEndpoint)
        {
            _unitOfWork = unitOfWork;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<ApiResponse> Handle(AcceptTripCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener el Viaje
            var trip = await _unitOfWork.TripRepositoryAsync.GetByIdAsync(request.request.TripId, cancellationToken);

            if (trip == null)
                return ApiResponse.FailResponse("El viaje no existe.");

            // 2. Obtener el Conductor
            // Usamos Specification para validar que exista y esté activo/aprobado si es necesario
            var driver = await _unitOfWork.DriverRepositoryAsync.GetByIdAsync(request.request.DriverId, cancellationToken);

            if (driver == null)
                return ApiResponse.FailResponse("El conductor no existe.");

            if (!driver.IsApproved || !driver.IsActive)
                return ApiResponse.FailResponse("El conductor no está habilitado para tomar viajes.");

            try
            {
                // 3. Lógica de Dominio (DDD)
                // Llamamos al método que creamos en la Entidad Trip.
                // Este método valida internamente: if (Status != Requested) throw...
                trip.AcceptTrip(driver.Id);

                // 4. Persistencia
                // Al modificar la entidad trackeada, EF Core detecta el cambio de estado y DriverId
                await _unitOfWork.TripRepositoryAsync.UpdateAsync(trip, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // --- AQUÍ ENTRA RABBITMQ ---
                // 5. Una vez que aseguramos que la BD guardó el cambio, avisamos al mundo.
                await _publishEndpoint.Publish(new TripAcceptedMessage
                {
                    TripId = trip.Id,
                    DriverId = driver.Id,
                    PassengerId = trip.PassengerId,
                    AcceptanceTime = DateTime.UtcNow
                }, cancellationToken);

                return ApiResponse.SuccessResponse(true, "Viaje aceptado correctamente. Dirígete al origen.");
            }
            catch (Exception ex)
            {
                // Aquí atrapamos la excepción de negocio lanzada por la entidad
                // Ej: "El viaje ya no está disponible" (porque otro driver lo ganó hace 1 segundo)
                return ApiResponse.FailResponse(ex.Message);
            }
        }
    }
}
