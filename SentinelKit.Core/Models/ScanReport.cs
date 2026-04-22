using System;
using System.Collections.Generic;

namespace SentinelKit.Core.Models;

public class ScanReport
{
    public string TargetIP { get; set; } = "";
    public DateTime ScanDate { get; set; }
    public List<SecurityFinding> Findings { get; set; } = new();
}
