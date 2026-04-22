using System;
using System.Linq;
using System.Threading.Tasks;
using SentinelKit.Core.Models;
using SentinelKit.Core.Services;
using SentinelKit.Infrastructure.Logging;

namespace SentinelKit.CLI
{
    public class CommandHandler
    {
        private readonly PortScanner _scanner;
        private readonly PasswordAnalyzer _passwordAnalyzer;
        private readonly HashService _hashService;
        private readonly SecurityAdvisor _advisor;
        private readonly ReportService _reportService;
        private readonly OpenAISecurityAnalyzer _aiAnalyzer;

        public CommandHandler()
        {
            _scanner = new PortScanner();
            _passwordAnalyzer = new PasswordAnalyzer();
            _hashService = new HashService();
            _advisor = new SecurityAdvisor();
            _reportService = new ReportService();
            _aiAnalyzer = new OpenAISecurityAnalyzer();
        }

        public async Task HandleCommand(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return;

            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var command = parts[0].ToLower();
            var target = parts.Length > 1 ? parts[1] : "";
            var flags = parts.Skip(2).ToList();

            try
            {
                switch (command)
                {
                    case "scan":
                        if (string.IsNullOrEmpty(target))
                        {
                            Logger.Error("Kullanım: scan <IP> [--quick | --full | --ports x,y]");
                            break;
                        }

                        int[] ports;

                        if (flags.Contains("--full"))
                        {
                            ports = Enumerable.Range(1, 1024).ToArray();
                        }
                        else if (flags.Contains("--quick"))
                        {
                            ports = new[] { 80, 443 };
                        }
                        else if (flags.Contains("--ports"))
                        {
                            var index = flags.IndexOf("--ports");
                            if (index + 1 < flags.Count)
                            {
                                var portList = flags[index + 1];
                                ports = portList.Split(',').Select(int.Parse).ToArray();
                            }
                            else
                            {
                                Logger.Error("--ports sonrası port listesi belirtilmelidir (örn: --ports 80,443)");
                                break;
                            }
                        }
                        else
                        {
                            ports = new[] { 21, 22, 23, 80, 443, 3306 };
                        }

                        await ExecuteScan(target, ports);
                        break;

                    case "password":
                        if (string.IsNullOrEmpty(target)) { Logger.Error("Kullanım: password [metin]"); break; }
                        var result = _passwordAnalyzer.Analyze(target);
                        Console.WriteLine(result);
                        break;

                    case "hash":
                        if (parts.Length < 3) { Logger.Error("Kullanım: hash [sha256|md5] [metin]"); break; }
                        var hash = _hashService.GenerateHash(parts[2], target);
                        Logger.Success($"Hash ({parts[1]}): {hash}");
                        break;

                    case "help":
                        ShowHelp();
                        break;

                    case "exit":
                        Environment.Exit(0);
                        break;

                    default:
                        Logger.Warning($"Bilinmeyen komut: {command}. Yardım için 'help' yazın.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Hata: {ex.Message}");
            }
        }

        private async Task ExecuteScan(string ip, int[] ports)
        {
            Logger.Info($"{ip} adresi taranıyor...");
            var results = await _scanner.ScanAsync(ip, ports);
            
            var analysis = _advisor.Analyze(results);

            Console.WriteLine("\n--- SECURITY REPORT ---\n");

            // JSON Rapor Oluşturma
            var report = new ScanReport
            {
                TargetIP = ip,
                ScanDate = DateTime.Now,
                Findings = analysis
            };

            var fileName = _reportService.SaveReport(report);

            // AI Analysis (OpenAI)
            Console.WriteLine("\n=== AI ANALYSIS (OpenAI) ===\n");
            var aiResult = await _aiAnalyzer.AnalyzeAsync(analysis);
            Console.WriteLine(aiResult);

            if (analysis.Count == 0)
            {
                Logger.Success("Kritik açık port bulunamadı.");
                Logger.Success($"\n[+] Rapor kaydedildi: {fileName}");
                return;
            }

            foreach (var item in analysis)
            {
                Console.WriteLine($"Port: {item.Port} ({item.Service})");
                Console.WriteLine($"Risk: {item.RiskLevel}");
                Console.WriteLine($"Advice: {item.Recommendation}");
                Console.WriteLine("----------------------");
            }

            Logger.Success($"\n[+] Rapor kaydedildi: {fileName}");
        }

        private void ShowHelp()
        {
            Console.WriteLine("\n--- SentinelKit Komut Listesi ---");
            Console.WriteLine("scan <IP> [flags]   : Port taraması yapar.");
            Console.WriteLine("   --quick          : Sadece popüler portlar (80, 443).");
            Console.WriteLine("   --full           : İlk 1024 portu tarar.");
            Console.WriteLine("   --ports 22,80    : Özel port listesini tarar.");
            Console.WriteLine("password <metin>    : Şifre güç analizi yapar.");
            Console.WriteLine("hash <tip> <metin>  : Metin için hash üretir (sha256, md5).");
            Console.WriteLine("help                : Komutları listeler.");
            Console.WriteLine("exit                : Uygulamadan çıkar.");
        }
    }
}
