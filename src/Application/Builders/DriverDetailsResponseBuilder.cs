using Domain.Entities;
using Models.Response._driver;
using Models.Response._vehicle;
using Models.Response._document;

namespace Application.Builders
{
    public static class DriverDetailsResponseBuilder
    {
        public static DriverDetailsResponse FromEntity(Driver driver)
        {
            if (driver == null) return null;

            return new DriverDetailsResponse
            {
                Id = driver.Id,
                FullName = driver.FullName,
                Email = driver.Email,
                PhoneNumber = driver.PhoneNumber,

                // Mapeo de Estados
                IsActive = driver.IsActive,
                IsApproved = driver.IsApproved,
                IsAvailable = driver.IsAvailable,

                // Mapeo de Reputación
                RatingAverage = driver.RatingAverage,
                RatingCount = driver.RatingCount,

                // Mapeo de Ubicación (Value Object -> DTO)
                CurrentLocation = driver.CurrentLocation == null ? null : new DriverLocationResponse
                {
                    Latitude = driver.CurrentLocation.Latitude,
                    Longitude = driver.CurrentLocation.Longitude
                },

                // Mapeo de Colecciones (Vehículos)
                Vehicles = driver.Vehicles.Select(v => new VehicleResponse
                {
                    Id = v.Id,
                    Brand = v.Brand,
                    Model = v.Model,
                    Plate = v.Plate,
                    Color = v.Color
                }).ToList(),

                // Mapeo de Colecciones (Documentos)
                Documents = driver.Documents.Select(d => new DriverDocumentResponse
                {
                    Id = d.Id,
                    Type = d.Type.ToString(), // Convertimos Enum a String
                    Number = d.Number,
                    IsVerified = d.IsVerified,
                    ExpirationDate = d.ExpirationDate
                }).ToList()
            };
        }
    }
}
