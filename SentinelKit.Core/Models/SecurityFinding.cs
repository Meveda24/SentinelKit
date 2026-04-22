namespace SentinelKit.Core.Models;

public class SecurityFinding
{
    public int Port { get; set; }
    public string Service { get; set; } = "";
    public string RiskLevel { get; set; } = "";
    public string Recommendation { get; set; } = "";
}
