using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications._vehicles
{
    public class GetVehicleByDriverIdSpec : Specification<Vehicle>
    {
        public GetVehicleByDriverIdSpec(Guid driverId)
        {
            Query
                .Where(a => a.DriverId == driverId)
                .AsNoTracking();
        }
    }
}
