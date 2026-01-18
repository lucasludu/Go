using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications._driverDocument
{
    public class GetDriverDocumentByIdSpecification : Specification<DriverDocument>
    {
        public GetDriverDocumentByIdSpecification(Guid driverId, Guid documentId)
        {
            Query
                .Where(d => d.DriverId == driverId && d.Id == documentId)
                .Include(d => d.Driver)
                .AsNoTracking();
        }
    }
}
