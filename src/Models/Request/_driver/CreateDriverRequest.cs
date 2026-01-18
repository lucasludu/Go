using Models.Request._document;
using Models.Request._vehicle;

namespace Models.Request._driver
{
    public class CreateDriverRequest
    {
        public DriverRequest Driver { get; set; }

        // Relación con vehículos
        public List<VehicleRequest> Vehicles { get; set; } = new();

        // Relación con documentos
        public List<DriverDocumentRequest> Documents { get; set; } = new();
    }
}
