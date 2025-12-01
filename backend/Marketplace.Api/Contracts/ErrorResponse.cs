namespace Marketplace.Api.Contracts;

public class ErrorResponse
{
    public ErrorResponse(string message, IEnumerable<string>? details = null)
    {
        Message = message;
        Details = details?.ToList() ?? new List<string>();
    }

    public string Message { get; }
    public List<string> Details { get; }
    public DateTimeOffset Timestamp { get; } = DateTimeOffset.UtcNow;
}
