namespace Models.Request._trip
{
    public class CompleteTripRequest
    {
        public Guid TripId { get; set; }
        public decimal FinalPrice { get; set; }
    }
}
