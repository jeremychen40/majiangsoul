namespace MajiangCheckin.Core.Models;

/// <summary>
/// Standardized result type for automation operations.
/// </summary>
public class OperationResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ErrorDetail { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static OperationResult Success(string message) => new()
    {
        IsSuccess = true,
        Message = message,
        Timestamp = DateTime.UtcNow
    };

    public static OperationResult Failure(string message, string? errorDetail = null) => new()
    {
        IsSuccess = false,
        Message = message,
        ErrorDetail = errorDetail,
        Timestamp = DateTime.UtcNow
    };
}
