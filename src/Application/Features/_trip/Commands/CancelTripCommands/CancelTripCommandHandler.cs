using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features._trip.Commands.CancelTripCommands
{
    public class CancelTripCommandHandler : IRequestHandler<CancelTripCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CancelTripCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(CancelTripCommand request, CancellationToken cancellationToken)
        {
            // 1. Buscar el viaje
            var trip = await _unitOfWork.TripRepositoryAsync.GetByIdAsync(request.TripId, cancellationToken);

            if (trip == null)
                return Response<bool>.FailResponse("El viaje no existe.");

            try
            {
                // 2. Lógica de Dominio (DDD)
                // Ejecutamos el método de la entidad que cambia el estado y valida
                trip.CancelTrip();

                // 3. Persistencia
                await _unitOfWork.TripRepositoryAsync.UpdateAsync(trip, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Response<bool>.SuccessResponse(true, "El viaje ha sido cancelado exitosamente.");
            }
            catch (Exception ex)
            {
                // Captura errores como "No se puede cancelar un viaje finalizado"
                return Response<bool>.FailResponse(ex.Message);
            }
        }
    }
}
