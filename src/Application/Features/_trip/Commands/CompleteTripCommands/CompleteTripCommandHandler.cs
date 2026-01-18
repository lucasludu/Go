using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features._trip.Commands.CompleteTripCommands
{
    public class CompleteTripCommandHandler : IRequestHandler<CompleteTripCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompleteTripCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(CompleteTripCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener el viaje
            var trip = await _unitOfWork.TripRepositoryAsync.GetByIdAsync(request.Request.TripId, cancellationToken);

            if (trip == null)
                return Response<bool>.FailResponse("El viaje no existe.");

            try
            {
                // 2. Lógica de Dominio (DDD)
                // Llamamos a trip.CompleteTrip(price).
                // Internamente la entidad valida:
                // - Que el estado sea 'Started' (no se puede completar un viaje cancelado o no iniciado)
                // - Asigna Status = Completed
                // - Asigna EndTime = DateTime.UtcNow
                // - Asigna el FinalPrice
                trip.CompleteTrip(request.Request.FinalPrice);

                // 3. Persistencia
                await _unitOfWork.TripRepositoryAsync.UpdateAsync(trip, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Response<bool>.SuccessResponse(true, "Viaje finalizado correctamente.");
            }
            catch (Exception ex)
            {
                // Atrapa errores como: "El viaje no ha comenzado"
                return Response<bool>.FailResponse(ex.Message);
            }
        }
    }
}
