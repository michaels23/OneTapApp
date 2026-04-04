namespace OneTapApp.Services;

public class ApiOptions
{
    public string BaseAddress { get; set; } = string.Empty;
    public int RetryCount { get; set; } = 3;
    public string EventsPath { get; set; } = "/events";
    public int OutboxProcessIntervalSeconds { get; set; } = 30;
}
