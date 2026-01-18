using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications._drivers
{
    public class DriverByIdSpec : Specification<Driver>
    {
        public DriverByIdSpec(Guid id)
        {
            Query
                .Where(d => d.Id == id)
                .Include(v => v.Vehicles)
                .Include(v => v.Documents)
                .AsNoTracking();
        }
    }
}
