namespace StarTechTask.Application.Dtos;

public record CreatePackageDto(
	decimal Weight,
	decimal Length,
	decimal Width,
	decimal Height,
	string SenderName,
	string ReceiverName,
	string ReceiverAddress
);
