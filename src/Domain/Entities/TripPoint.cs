using Domain.Commons;

namespace Domain.Entities
{
    public class TripPoint : BaseEntity
    {
        public Guid TripId { get; private set; }
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public DateTime Timestamp { get; private set; }


        public TripPoint(Guid tripId, double latitude, double longitude)
        {
            TripId = tripId;
            Latitude = latitude;
            Longitude = longitude;
            Timestamp = DateTime.UtcNow;
        }

        protected TripPoint() { }
    }
}
