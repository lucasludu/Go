using Application.Interfaces;
using Application.Specifications._trip;
using Application.Wrappers;
using AutoMapper;
using MediatR;
using Models.Response._trip;

namespace Application.Features._trip.Queries.GetTripByIdQueries
{
    public class GetTripByIdQueryHandler : IRequestHandler<GetTripByIdQuery, Response<TripResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTripByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Response<TripResponse>> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
        {
            // 1. Usamos la especificación para traer el viaje + puntos
            var spec = new TripByIdWithPointsSpec(request.id);
            var trip = await _unitOfWork.TripRepositoryAsync.FirstOrDefaultAsync(spec, cancellationToken);

            // 2. Validar existencia
            if (trip == null)
                return Response<TripResponse>.FailResponse("Trip not found");

            var tripResponse = _mapper.Map<TripResponse>(trip);

            return Response<TripResponse>.SuccessResponse(tripResponse);
        }
    }
}
