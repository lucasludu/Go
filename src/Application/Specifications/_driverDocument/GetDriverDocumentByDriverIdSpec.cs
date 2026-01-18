using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications._driverDocument
{
    public class GetDriverDocumentByDriverIdSpec : Specification<DriverDocument>
    {
        public GetDriverDocumentByDriverIdSpec(Guid guid)
        {
            Query
                .Where(d => d.DriverId == guid)
                .Include(d => d.Driver)
                .AsNoTracking();
        }
    }
}
