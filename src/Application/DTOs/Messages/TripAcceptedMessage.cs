namespace Application.DTOs.Messages
{
    // Este es el contrato entre el que publica y el que consume.
    public record TripAcceptedMessage
    {
        public Guid TripId { get; init; }
        public Guid DriverId { get; init; }
        public Guid PassengerId { get; init; }
        public DateTime AcceptanceTime { get; init; }
    }
}
