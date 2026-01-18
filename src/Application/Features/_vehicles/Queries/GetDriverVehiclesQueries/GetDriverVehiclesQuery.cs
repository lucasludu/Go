using Application.Wrappers;
using MediatR;
using Models.Response._vehicle;

namespace Application.Features._vehicles.Queries.GetDriverVehiclesQueries
{
    public record GetDriverVehiclesQuery (Guid driverId) : IRequest<Response<IEnumerable<VehicleResponse>>>;
}
