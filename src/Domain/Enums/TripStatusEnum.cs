namespace Domain.Enums
{
    public enum TripStatusEnum
    {
        Requested = 1,  // Pasajero lo pidió, buscando driver
        Accepted = 2,   // Driver aceptó
        Started = 3,    // Pasajero subió, viaje en curso
        Completed = 4,  // Llegaron al destino
        Cancelled = 5   // Cancelado por alguien
    }
}
