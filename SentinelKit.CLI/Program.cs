using System;
using System.Threading.Tasks;
using SentinelKit.Infrastructure.Logging;

namespace SentinelKit.CLI
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Clear();
            PrintBanner();

            var handler = new CommandHandler();

            while (true)
            {
                Logger.Command("\nSentinelKit > ");
                var input = Console.ReadLine();
                
                if (string.IsNullOrEmpty(input)) continue;
                
                await handler.HandleCommand(input);
            }
        }

        static void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"
   _____            _   _             _ _  ___ _   
  / ____|          | | (_)           | | |/ (_) |  
 | (___   ___ _ __ | |_ _ _ __   ___ | | ' / _| |_ 
  \___ \ / _ \ '_ \| __| | '_ \ / _ \| |  < | | __|
  ____) |  __/ | | | |_| | | | |  __/| | . \| | |_ 
 |_____/ \___|_| |_|\__|_|_| |_|\___||_|_|\_\_|\__|
            ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("--- Profesyonel Güvenlik Araç Seti v1.0 ---\n");
            Console.ResetColor();
        }
    }
}
