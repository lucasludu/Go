using Application.Wrappers;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Queries.GetDriverByIdQueries
{
    public record GetDriverByIdQuery(Guid Id) : IRequest<Response<DriverDetailsResponse>>;
}
