namespace Models.Request._trip
{
    public class AcceptTripRequest
    {
        public Guid TripId { get; set; }
        public Guid DriverId { get; set; }
    }
}
