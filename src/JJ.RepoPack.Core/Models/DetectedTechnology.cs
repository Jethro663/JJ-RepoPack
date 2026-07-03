namespace JJ.RepoPack.Core.Models;

public class DetectedTechnology
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Confidence { get; set; } = 90;
    public string Evidence { get; set; } = string.Empty;
}
