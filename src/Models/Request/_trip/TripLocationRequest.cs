namespace Models.Request._trip
{
    public class TripLocationRequest
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Address { get; set; }
    }
}
