using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using SentinelKit.Core.Interfaces;
using SentinelKit.Core.Models;

namespace SentinelKit.Core.Services
{
    public class PortScanner : IScanner
    {
        public async Task<List<PortInfo>> ScanAsync(string ip, int[] ports)
        {
            var results = new List<PortInfo>();
            var tasks = new List<Task>();

            foreach (var port in ports)
            {
                tasks.Add(Task.Run(async () =>
                {
                    bool isOpen = await IsPortOpen(ip, port);

                    lock (results)
                    {
                        results.Add(new PortInfo
                        {
                            Port = port,
                            IsOpen = isOpen,
                            Service = GetServiceName(port)
                        });
                    }
                }));
            }

            await Task.WhenAll(tasks);
            return results.OrderBy(p => p.Port).ToList();
        }

        private async Task<bool> IsPortOpen(string ip, int port)
        {
            try
            {
                using var client = new TcpClient();
                var connectTask = client.ConnectAsync(ip, port);
                var timeoutTask = Task.Delay(500); // 0.5s timeout

                var completed = await Task.WhenAny(connectTask, timeoutTask);
                return completed == connectTask && client.Connected;
            }
            catch
            {
                return false;
            }
        }

        private string GetServiceName(int port)
        {
            return port switch
            {
                21 => "FTP",
                22 => "SSH",
                23 => "Telnet",
                25 => "SMTP",
                53 => "DNS",
                80 => "HTTP",
                110 => "POP3",
                143 => "IMAP",
                443 => "HTTPS",
                445 => "SMB",
                3306 => "MySQL",
                3389 => "RDP",
                8080 => "HTTP-Proxy",
                _ => "Unknown"
            };
        }
    }
}
