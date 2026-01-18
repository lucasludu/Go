using Application.Interfaces;
using Application.Specifications._trip;
using Application.Wrappers;
using AutoMapper;
using MediatR;
using Models.Response._trip;

namespace Application.Features._trip.Queries.GetTripRouteQueries
{
    public class GetTripRouteQueryHandler : IRequestHandler<GetTripRouteQuery, Response<TripRouteResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTripRouteQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Response<TripRouteResponse>> Handle(GetTripRouteQuery request, CancellationToken cancellationToken)
        {
            // 1. Usamos la Specification que ya creamos (TripByIdWithPointsSpec)
            // Esta spec hace el INCLUDE de la tabla TripPoints
            var spec = new TripByIdWithPointsSpec(request.TripId);
            var trip = await _unitOfWork.TripRepositoryAsync.FirstOrDefaultAsync(spec, cancellationToken);

            if (trip == null)
                return Response<TripRouteResponse>.FailResponse("El viaje no existe.");

            // 2. Ordenar los puntos (CRÍTICO)
            // Aunque la BD suele devolverlos en orden, asegurar el ordenamiento por fecha en memoria
            // garantiza que la línea del mapa se dibuje secuencialmente.
            var orderedPoints = trip.TripPoints
                .OrderBy(p => p.Timestamp)
                .ToList();

            // 3. Mapeo Manual o con AutoMapper
            // Como queremos mapear una sub-lista ordenada a una propiedad específica,
            // a veces es más claro hacerlo manual o preparar el objeto source.

            var response = new TripRouteResponse
            {
                TripId = trip.Id,
                Points = _mapper.Map<List<TripPointResponse>>(orderedPoints)
            };

            return Response<TripRouteResponse>.SuccessResponse(response);
        }
    }
}
