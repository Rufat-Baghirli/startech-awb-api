namespace StarTechTask.Application.Dtos;

public record PackageDto(
    int Id,
    decimal Weight,
    decimal Length,
    decimal Width,
    decimal Height,
    string SenderName,
    string ReceiverName,
    string ReceiverAddress,
    string TrackingNumber,
    DateTime CreatedAt,
    Guid CreatedByClientId
);
