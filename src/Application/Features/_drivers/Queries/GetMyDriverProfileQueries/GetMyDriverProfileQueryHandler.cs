using Application.Wrappers;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Queries.GetMyDriverProfileQueries
{
    public class GetMyDriverProfileQueryHandler : IRequestHandler<GetMyDriverProfileQuery, Response<DriverDetailsResponse>>
    {
        public Task<Response<DriverDetailsResponse>> Handle(GetMyDriverProfileQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
