namespace OneTapApp.Services;

public record OutboxItem(Guid Id, string Path, string Payload, DateTime CreatedUtc);
