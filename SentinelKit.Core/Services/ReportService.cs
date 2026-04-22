using System;
using System.IO;
using System.Text.Json;
using SentinelKit.Core.Models;

namespace SentinelKit.Core.Services;

public class ReportService
{
    public string SaveReport(ScanReport report)
    {
        // Bonus: Reports klasörü oluşturma
        if (!Directory.Exists("reports"))
        {
            Directory.CreateDirectory("reports");
        }

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize(report, options);
        
        var fileName = $"reports/report_{report.TargetIP.Replace('.', '_')}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
        File.WriteAllText(fileName, json);
        
        return fileName;
    }
}
