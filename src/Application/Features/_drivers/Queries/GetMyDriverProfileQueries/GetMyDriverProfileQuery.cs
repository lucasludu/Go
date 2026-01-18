using Application.Wrappers;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Queries.GetMyDriverProfileQueries
{
    public record GetMyDriverProfileQuery 
        : IRequest<Response<DriverDetailsResponse>>;
}
