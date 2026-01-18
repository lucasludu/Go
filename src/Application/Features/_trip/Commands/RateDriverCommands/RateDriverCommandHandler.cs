using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features._trip.Commands.RateDriverCommands
{
    public class RateDriverCommandHandler : IRequestHandler<RateDriverCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RateDriverCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(RateDriverCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener el Viaje
            var trip = await _unitOfWork.TripRepositoryAsync.GetByIdAsync(request.TripId, cancellationToken);
            if (trip == null) 
                return Response<bool>.FailResponse("Viaje no encontrado.");

            // Validar que tenga driver asignado (por seguridad)
            if (trip.DriverId == null) 
                return Response<bool>.FailResponse("Este viaje no tuvo conductor.");

            // 2. Obtener el Conductor asociado al viaje
            var driver = await _unitOfWork.DriverRepositoryAsync.GetByIdAsync(trip.DriverId.Value, cancellationToken);
            if (driver == null) 
                return Response<bool>.FailResponse("Conductor no encontrado.");

            try
            {
                // A. Marcar el viaje como calificado
                trip.RateTrip(request.Stars, request.Comment);

                // B. Actualizar el promedio del conductor
                driver.ReceiveRating(request.Stars);

                // 4. Persistencia (Transaccional)
                // Modificamos dos entidades, así que hacemos Update en ambas
                await _unitOfWork.TripRepositoryAsync.UpdateAsync(trip, cancellationToken);
                await _unitOfWork.DriverRepositoryAsync.UpdateAsync(driver, cancellationToken);

                // El SaveChanges impacta ambas actualizaciones en una sola transacción de BD
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Response<bool>.SuccessResponse(true, "Calificación enviada correctamente.");
            }
            catch (Exception ex)
            {
                return Response<bool>.FailResponse(ex.Message);
            }
        }
    }
}
