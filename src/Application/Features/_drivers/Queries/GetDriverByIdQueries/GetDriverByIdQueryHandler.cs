using Application.Builders;
using Application.Constants;
using Application.Interfaces;
using Application.Specifications._drivers;
using Application.Wrappers;
using Domain.Entities;
using MediatR;
using Models.Response._driver;

namespace Application.Features._drivers.Queries.GetDriverByIdQueries
{
    public class GetDriverByIdQueryHandler : IRequestHandler<GetDriverByIdQuery, Response<DriverDetailsResponse>>
    {
        private readonly IRepositoryAsync<Driver> _driverRepositoryAsync;

        public GetDriverByIdQueryHandler(IRepositoryAsync<Driver> driverRepositoryAsync)
        {
            _driverRepositoryAsync = driverRepositoryAsync;
        }

        public async Task<Response<DriverDetailsResponse>> Handle(GetDriverByIdQuery request, CancellationToken cancellationToken)
        {
            var driverSpec = new DriverByIdSpec(request.Id);
            var driver = await _driverRepositoryAsync.FirstOrDefaultAsync(driverSpec, cancellationToken);

            if (driver == null)
                return Response<DriverDetailsResponse>.FailResponse(DriverEndpointMessages.NotFound);

            var dto = DriverDetailsResponseBuilder.FromEntity(driver);

            return Response<DriverDetailsResponse>.SuccessResponse(dto, ApiMessages.Success());
        }
    }

}
