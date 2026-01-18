namespace Models.Response._trip
{
    public class TripResponse
    {
        public Guid Id { get; set; }
        public Guid PassengerId { get; set; }
        public Guid? DriverId { get; set; }

        public TripLocationResponse Origin { get; set; }
        public TripLocationResponse Destination { get; set; }

        public string Status { get; set; } // Devolvemos el string del Enum

        public decimal EstimatedPrice { get; set; }
        public decimal? FinalPrice { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime CreatedAt { get; set; }

        // Opcional: El rastro GPS para dibujar el mapa
        public List<TripPointResponse> Route { get; set; }
    }

    public class TripLocationResponse
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Address { get; set; }
    }

    public class TripPointResponse
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
