using Application.Wrappers;
using MediatR;
using Models.Response._trip;

namespace Application.Features._trip.Queries.GetTripByIdQueries
{
    public record GetTripByIdQuery(Guid id) : IRequest<Response<TripResponse>>;
}
