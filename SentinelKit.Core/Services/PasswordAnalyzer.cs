using System;
using System.Linq;
using System.Text;
using SentinelKit.Core.Interfaces;

namespace SentinelKit.Core.Services
{
    public class PasswordAnalyzer : IAnalyzer
    {
        public string Analyze(string password)
        {
            if (string.IsNullOrEmpty(password)) return "Şifre boş olamaz.";

            int score = 0;
            var feedback = new StringBuilder();

            if (password.Length >= 8) score++;
            else feedback.AppendLine("- Şifre en az 8 karakter olmalıdır.");

            if (password.Any(char.IsUpper)) score++;
            else feedback.AppendLine("- Büyük harf içermelidir.");

            if (password.Any(char.IsLower)) score++;
            else feedback.AppendLine("- Küçük harf içermelidir.");

            if (password.Any(char.IsDigit)) score++;
            else feedback.AppendLine("- Rakam içermelidir.");

            if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;
            else feedback.AppendLine("- Özel karakter içermelidir.");

            string strength = score switch
            {
                5 => "Çok Güçlü",
                4 => "Güçlü",
                3 => "Orta",
                2 => "Zayıf",
                _ => "Çok Zayıf"
            };

            var result = new StringBuilder();
            result.AppendLine($"[!] Analiz Sonucu: {strength}");
            if (feedback.Length > 0)
            {
                result.AppendLine("Öneriler:");
                result.Append(feedback);
            }

            return result.ToString();
        }
    }
}
