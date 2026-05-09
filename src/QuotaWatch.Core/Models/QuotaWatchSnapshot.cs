namespace QuotaWatch.Core.Models;

public class QuotaWatchSnapshot
{
    public DateTime GeneratedAt { get; set; }
    public List<ProviderSnapshot> Providers { get; set; }

    public QuotaWatchSnapshot()
    {
        GeneratedAt = DateTime.UtcNow;
        Providers = new List<ProviderSnapshot>();
    }
}
