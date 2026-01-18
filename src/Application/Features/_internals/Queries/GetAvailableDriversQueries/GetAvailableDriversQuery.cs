using Application.Wrappers;
using MediatR;
using Models.Request._driver;

namespace Application.Features._internals.Queries.GetAvailableDriversQueries
{
    public record GetAvailableDriversQuery(double lat, double lng, double radius) : IRequest<Response<List<AvailableDriverResponse>>>;

    public record GetAvailableDriversQueryHandler : IRequestHandler<GetAvailableDriversQuery, Response<List<AvailableDriverResponse>>>
    {
        public Task<Response<List<AvailableDriverResponse>>> Handle(GetAvailableDriversQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
