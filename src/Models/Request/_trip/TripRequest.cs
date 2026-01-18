namespace Models.Request._trip
{
    public class TripRequest
    {
        public Guid PassengerId { get; set; } // En un futuro esto vendría del Token JWT
        public TripLocationRequest Origin { get; set; }
        public TripLocationRequest Destination { get; set; }
        public decimal EstimatedPrice { get; set; } // Calculado por el front o un servicio previo
    }
}
