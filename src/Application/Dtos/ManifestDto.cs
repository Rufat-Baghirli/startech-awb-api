namespace StarTechTask.Application.Dtos;

public record ManifestDto(
    string ManifestNumber,
    string FlightNumber,
    string DepartureAirport,
    string ArrivalAirport,
    DateTime DepartureDate,
    decimal TotalWeight,
    List<PackageDto> Packages,
    DateTime CreatedAt,
    Guid CreatedByClientId
);
