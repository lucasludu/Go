namespace Domain.ValueObjects
{
    // Usamos 'record' que es inmutable y perfecto para Value Objects en C#
    public record Location(double Latitude, double Longitude, string? Address);
}
