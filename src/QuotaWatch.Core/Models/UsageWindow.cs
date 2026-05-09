namespace QuotaWatch.Core.Models;

public class UsageWindow
{
    public string Id { get; set; }
    public string Label { get; set; }
    public int UsedPercent { get; set; }
    public int LeftPercent { get; set; }
    public bool Estimated { get; set; }

    public UsageWindow(string id, string label, int usedPercent, int leftPercent, bool estimated = false)
    {
        Id = id;
        Label = label;
        UsedPercent = usedPercent;
        LeftPercent = leftPercent;
        Estimated = estimated;
    }
}
