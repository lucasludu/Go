using Models.Response._vehicle;

namespace Models.Request._driver
{
    public class AvailableDriverResponse
    {
        public Guid DriverId { get; set; }
        public string FullName { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public VehicleResponse Vehicle { get; set; }
    }
}
