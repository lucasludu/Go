using Application.Interfaces;
using Application.Specifications._vehicles;
using Application.Wrappers;
using AutoMapper;
using MediatR;
using Models.Response._vehicle;

namespace Application.Features._vehicles.Queries.GetDriverVehiclesQueries
{
    public class GetDriverVehiclesQueryHandler : IRequestHandler<GetDriverVehiclesQuery, Response<IEnumerable<VehicleResponse>>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetDriverVehiclesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<VehicleResponse>>> Handle(GetDriverVehiclesQuery request, CancellationToken cancellationToken)
        {
            var vehicleSpec = new GetVehicleByDriverIdSpec(request.driverId);
            var vehicles = await _unitOfWork.VehicleRepositoryAsync.ListAsync(vehicleSpec, cancellationToken);

            if (vehicles == null)
                return Response<IEnumerable<VehicleResponse>>.FailResponse("Vehicles not found");


            var vehiclesDto = _mapper.Map<IEnumerable<VehicleResponse>>(vehicles);

            return Response<IEnumerable<VehicleResponse>>.SuccessResponse(vehiclesDto);
        }
    }

}
