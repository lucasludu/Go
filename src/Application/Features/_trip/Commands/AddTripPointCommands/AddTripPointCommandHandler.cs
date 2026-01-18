using Application.Interfaces;
using Application.Wrappers;
using Domain.Enums;
using MediatR;

namespace Application.Features._trip.Commands.AddTripPointCommands
{
    public class AddTripPointCommandHandler : IRequestHandler<AddTripPointCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddTripPointCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<bool>> Handle(AddTripPointCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener el viaje (Aggregate Root)
            // No hace falta incluir los puntos anteriores, solo necesitamos la entidad padre
            var trip = await _unitOfWork.TripRepositoryAsync.GetByIdAsync(request.request.TripId, cancellationToken);

            if (trip == null)
                return Response<bool>.FailResponse("El viaje no existe.");

            // 2. Lógica de Dominio (DDD)
            // Usamos el método AddRoutePoint que creamos en la entidad Trip.
            // Este método valida internamente que el Status sea 'Started'.
            // Si el viaje no ha empezado, simplemente ignoramos el punto (o lanzamos error, según prefieras).

            // Verificamos el estado antes para dar un mensaje claro si falla
            if (trip.Status != TripStatusEnum.Started)
            {
                // Opción A: Devolver error (estricto)
                return Response<bool>.FailResponse("No se pueden guardar puntos GPS si el viaje no está en curso (Started).");

                // Opción B: Ignorar silenciosamente (permisivo, común en tracking para no saturar logs)
                // return Response<bool>.SuccessResponse(true, "Ignored");
            }

            trip.AddRoutePoint(request.request.Latitude, request.request.Longitude);

            // 3. Persistencia
            // Al actualizar el Padre (Trip), EF Core detecta que se agregó un hijo a la lista TripPoints
            // y generará el INSERT en la tabla TripPoints automáticamente.
            await _unitOfWork.TripRepositoryAsync.UpdateAsync(trip, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<bool>.SuccessResponse(true, "Punto GPS guardado.");
        }
    }
}
