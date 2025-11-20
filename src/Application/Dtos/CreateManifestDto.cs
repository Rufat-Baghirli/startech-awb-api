namespace StarTechTask.Application.Dtos;

public record CreateManifestDto(
    string FlightNumber,
    string DepartureAirport,
    string ArrivalAirport,
    DateTime DepartureDate,
    List<int> PackageIds
);
