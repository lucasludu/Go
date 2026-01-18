using Application.Interfaces;
using Application.Wrappers;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features._trip.Commands.RequestTripCommands
{
    public class RequestTripCommandHandler : IRequestHandler<RequestTripCommand, Response<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RequestTripCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<Guid>> Handle(RequestTripCommand request, CancellationToken cancellationToken)
        {
            var req = request.Request;

            // 1. Convertir DTOs a Value Objects (DDD)
            var originLocation = new Location(req.Origin.Latitude, req.Origin.Longitude, req.Origin.Address);
            var destinationLocation = new Location(req.Destination.Latitude, req.Destination.Longitude, req.Destination.Address);

            // 2. Crear la Entidad Trip (Aggregate Root)
            var newTrip = new Trip(
                req.PassengerId,
                originLocation,
                destinationLocation,
                req.EstimatedPrice
            );

            // 3. Persistencia
            await _unitOfWork.TripRepositoryAsync.AddAsync(newTrip, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 4. Retornar el ID
            return Response<Guid>.SuccessResponse(newTrip.Id, "Trip requested successfully. Waiting for driver.");
        }
    }
}
