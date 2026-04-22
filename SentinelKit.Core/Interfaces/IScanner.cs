using System.Collections.Generic;
using System.Threading.Tasks;
using SentinelKit.Core.Models;

namespace SentinelKit.Core.Interfaces
{
    public interface IScanner
    {
        Task<List<PortInfo>> ScanAsync(string ip, int[] ports);
    }
}
