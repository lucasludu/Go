namespace Models.Response._trip
{
    public class TripRouteResponse
    {
        public Guid TripId { get; set; }
        // La lista ordenada de coordenadas para dibujar la polilínea
        public List<TripPointResponse> Points { get; set; }
    }
}
