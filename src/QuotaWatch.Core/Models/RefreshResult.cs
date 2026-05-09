namespace QuotaWatch.Core.Models;

public class RefreshResult
{
    public string ProviderId { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime RefreshedAt { get; set; }

    public RefreshResult(string providerId, bool success, string? errorMessage = null)
    {
        ProviderId = providerId;
        Success = success;
        ErrorMessage = errorMessage;
        RefreshedAt = DateTime.UtcNow;
    }
}
