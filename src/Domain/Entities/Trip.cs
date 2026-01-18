using Domain.Commons;
using Domain.Enums;
using Domain.ValueObjects;
using System.Net.NetworkInformation;

namespace Domain.Entities
{
    public class Trip : BaseEntity
    {
        public Guid PassengerId { get; private set; } // ID del usuario app
        public Guid? DriverId { get; private set; }   // Null hasta que alguien lo acepte

        // Usamos OwnsOne en EF Core para guardar Lat/Lng en la misma tabla Trip
        public Location Origin { get; private set; }
        public Location Destination { get; private set; }

        public TripStatusEnum Status { get; private set; }

        public DateTime? StartTime { get; private set; }
        public DateTime? EndTime { get; private set; }

        // DINERO 💰
        public decimal EstimatedPrice { get; private set; } // Precio calculado antes
        public decimal? FinalPrice { get; private set; }    // Precio real (si hubo desvíos o espera)

        public int? Rating { get; private set; }
        public string? Comment { get; private set; }

        // TRAYECTO REAL (GPS Puntos) 📍
        public ICollection<TripPoint> TripPoints { get; private set; }


        public Trip(Guid passengerId, Location origin, Location destination, decimal estimatedPrice)
        {
            PassengerId = passengerId;
            Origin = origin;
            Destination = destination;
            EstimatedPrice = estimatedPrice;
            Status = TripStatusEnum.Requested;
            TripPoints = new List<TripPoint>();
        }

        protected Trip() { }


        // --- MÉTODOS DE COMPORTAMIENTO (DDD) ---

        public void AcceptTrip(Guid driverId)
        {
            if (Status != TripStatusEnum.Requested) 
                throw new Exception("El viaje ya no está disponible.");
            DriverId = driverId;
            Status = TripStatusEnum.Accepted;
        }

        public void StartTrip()
        {
            if (Status != TripStatusEnum.Accepted) 
                throw new Exception("El viaje debe estar aceptado para iniciarse.");
            Status = TripStatusEnum.Started;
            StartTime = DateTime.UtcNow;
        }

        public void CompleteTrip(decimal finalPrice)
        {
            if (Status != TripStatusEnum.Started) 
                throw new Exception("El viaje no ha comenzado.");
            Status = TripStatusEnum.Completed;
            EndTime = DateTime.UtcNow;
            FinalPrice = finalPrice;
        }

        public void CancelTrip()
        {
            // Regla de Negocio: No puedes cancelar un viaje que ya terminó.
            if (Status == TripStatusEnum.Completed)
                throw new Exception("No se puede cancelar un viaje que ya ha finalizado.");

            // Opcional: Podrías restringir cancelar viajes ya iniciados (Started) 
            // si tu política de cobros así lo define, pero por ahora lo permitimos.

            Status = TripStatusEnum.Cancelled;
            EndTime = DateTime.UtcNow; // Registramos cuándo se canceló
        }

        // Método para ir guardando el "rastro" del GPS
        public void AddRoutePoint(double lat, double lng)
        {
            if (Status == TripStatusEnum.Started)
            {
                TripPoints.Add(new TripPoint(this.Id, lat, lng));
            }
        }

        /// <summary>
        /// Método para calificar.
        /// </summary>
        /// <param name="stars"></param>
        /// <param name="comment"></param>
        public void RateTrip(int stars, string? comment)
        {
            if (Status != TripStatusEnum.Completed)
                throw new Exception("Solo se pueden calificar viajes finalizados (Completed).");

            if (Rating.HasValue)
                throw new Exception("Este viaje ya fue calificado.");

            Rating = stars;
            Comment = comment;
        }

    }
}
