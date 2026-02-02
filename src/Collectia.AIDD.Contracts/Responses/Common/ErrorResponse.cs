namespace Collectia.AIDD.Contracts.Responses.Common;

public class ErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Path { get; set; }
    public string? Details { get; set; }
}
