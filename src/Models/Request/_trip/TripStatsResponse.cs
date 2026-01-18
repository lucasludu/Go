namespace Models.Response._trip
{
    public class TripStatsResponse
    {
        /// <summary>
        /// Cantidad total de viajes completados por el driver
        /// </summary>
        public int CompletedTrips { get; set; }

        /// <summary>
        /// Cantidad de viajes cancelados por el driver o el pasajero
        /// </summary>
        public int CancelledTrips { get; set; }

        /// <summary>
        /// Calificación promedio del driver (ej. 1 a 5 estrellas)
        /// </summary>
        public double Rating { get; set; }

        /// <summary>
        /// Tiempo promedio de aceptación de viajes en segundos
        /// </summary>
        public double AvgAcceptanceTimeSeconds { get; set; }

        /// <summary>
        /// Último viaje completado (fecha/hora)
        /// </summary>
        public DateTime? LastTripAt { get; set; }
    }
}
