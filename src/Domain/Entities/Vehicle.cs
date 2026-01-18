using Domain.Commons;

namespace Domain.Entities
{
    public class Vehicle : BaseEntity
    {
      
        public Guid DriverId { get; private set; }

        public string Brand { get; private set; }
        public string Model { get; private set; }
        public int Year { get; private set; }
        public string Plate { get; private set; }
        public string Color { get; private set; }

        public bool IsActive { get; private set; }

        public Driver Driver { get; private set; }

        public Vehicle(Guid driverId, string brand, string model, int year, string plate, string color)
        {
            DriverId = driverId;
            Brand = brand;
            Model = model;
            Year = year;
            Plate = plate;
            Color = color;

            IsActive = true;
        }

        protected Vehicle() { }

        // MÉTODOS DE COMPORTAMIENTO

        // Actualizar datos del vehículo
        public void UpdateVehicleDetails(string brand, string model, int year, string plate, string color)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Plate = plate;
            Color = color;
        }

        // Cambiar estado (Activo/Inactivo) - útil para borrado lógico
        public void SetActiveStatus(bool isActive)
        {
            IsActive = isActive;
        }

    }
}
