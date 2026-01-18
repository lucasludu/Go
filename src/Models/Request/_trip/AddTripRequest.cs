namespace Models.Request._trip
{
    public class AddTripRequest
    {
        public Guid TripId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
