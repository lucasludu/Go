using Models.Response._document;
using Models.Response._vehicle;

namespace Models.Response._driver
{
    public class DriverDetailsResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // Estado
        public bool IsActive { get; set; }
        public bool IsApproved { get; set; }
        public bool IsAvailable { get; set; }

        // Reputación
        public double RatingAverage { get; set; }
        public int RatingCount { get; set; }

        // Ubicación (puede ser nula si no está conectado)
        public DriverLocationResponse? CurrentLocation { get; set; }

        // Relación con vehículos
        public List<VehicleResponse> Vehicles { get; set; } = new();

        // Relación con documentos
        public List<DriverDocumentResponse> Documents { get; set; } = new();
    }
}
