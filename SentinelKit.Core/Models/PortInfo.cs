namespace SentinelKit.Core.Models
{
    public class PortInfo
    {
        public int Port { get; set; }
        public bool IsOpen { get; set; }
        public string Service { get; set; } = "Unknown";

        public override string ToString()
        {
            return $"Port {Port}: {(IsOpen ? "Open" : "Closed")} ({Service})";
        }
    }
}
