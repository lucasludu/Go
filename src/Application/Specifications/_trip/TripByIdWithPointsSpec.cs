using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications._trip
{
    public class TripByIdWithPointsSpec : Specification<Trip>
    {
        public TripByIdWithPointsSpec(Guid tripId)
        {
            Query.Where(t => t.Id == tripId);

            Query.Include(t => t.TripPoints)
                 .Where(p => p.TripPoints.Any()); // Opcional, solo asegurar carga

            // Nota: Origin y Destination se cargan solos porque son Owned Types (están en la misma tabla)
        }
    }
}
