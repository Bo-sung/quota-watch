namespace QuotaWatch.Core.Models;

public class AuthInfo
{
    public AuthMode Mode { get; set; }
    public DateTime DetectedAt { get; set; }

    public AuthInfo(AuthMode mode)
    {
        Mode = mode;
        DetectedAt = DateTime.UtcNow;
    }
}
