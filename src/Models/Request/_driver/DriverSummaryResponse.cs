using Models.Response._document;
using Models.Response._trip;
using Models.Response._vehicle;

namespace Models.Request._driver
{
    public class DriverSummaryResponse
    {
        public Guid DriverId { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }
        public bool IsApproved { get; set; }
        public bool IsAvailable { get; set; }
        public List<DriverDocumentResponse> Documents { get; set; }
        public List<VehicleResponse> Vehicles { get; set; }
        public TripStatsResponse TripsSummary { get; set; }
    }
}
