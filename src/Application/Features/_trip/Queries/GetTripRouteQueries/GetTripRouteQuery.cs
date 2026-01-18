using Application.Wrappers;
using MediatR;
using Models.Response._trip;

namespace Application.Features._trip.Queries.GetTripRouteQueries
{
    public record GetTripRouteQuery(Guid TripId) : IRequest<Response<TripRouteResponse>>;
}
