using System.Collections.Generic;
using SentinelKit.Core.Models;

namespace SentinelKit.Core.Services;

public class SecurityAdvisor
{
    public List<SecurityFinding> Analyze(List<PortInfo> ports)
    {
        var findings = new List<SecurityFinding>();

        foreach (var port in ports)
        {
            if (!port.IsOpen) continue;

            var finding = new SecurityFinding
            {
                Port = port.Port,
                Service = port.Service,
                RiskLevel = GetRisk(port.Port),
                Recommendation = GetRecommendation(port.Port)
            };

            findings.Add(finding);
        }

        return findings;
    }

    private string GetRisk(int port)
    {
        return port switch
        {
            22 => "Medium",
            23 => "High",
            21 => "Medium",
            80 => "Low",
            3306 => "Medium",
            _ => "Unknown"
        };
    }

    private string GetRecommendation(int port)
    {
        return port switch
        {
            22 => "Use SSH keys instead of password login",
            23 => "Disable Telnet (insecure protocol)",
            21 => "Disable FTP or use SFTP",
            80 => "Consider using HTTPS instead",
            3306 => "Restrict MySQL access to localhost",
            _ => "No recommendation available"
        };
    }
}
