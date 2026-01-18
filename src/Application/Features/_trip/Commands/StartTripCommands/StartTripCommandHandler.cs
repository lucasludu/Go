using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features._trip.Commands.StartTripCommands
{
    public class StartTripCommandHandler : IRequestHandler<StartTripCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public StartTripCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(StartTripCommand request, CancellationToken cancellationToken)
        {
            // 1. Buscar el viaje
            var trip = await _unitOfWork.TripRepositoryAsync.GetByIdAsync(request.TripId, cancellationToken);

            if (trip == null)
                return Response<bool>.FailResponse("El viaje no existe.");

            try
            {
                // 2. Ejecutar lógica de Dominio (DDD)
                // Llama al método trip.StartTrip() que definimos en la entidad.
                // Internamente valida:
                // - Que el estado sea 'Accepted'
                // - Asigna Status = Started
                // - Asigna StartTime = DateTime.UtcNow
                trip.StartTrip();

                // 3. Guardar cambios
                await _unitOfWork.TripRepositoryAsync.UpdateAsync(trip, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Response<bool>.SuccessResponse(true, "El viaje ha comenzado. ¡Buen viaje!");
            }
            catch (Exception ex)
            {
                // Captura errores de negocio (ej. "El viaje no estaba aceptado")
                return Response<bool>.FailResponse(ex.Message);
            }
        }
    }
}
