using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenAI.Chat;
using SentinelKit.Core.Models;

namespace SentinelKit.Core.Services;

public class OpenAISecurityAnalyzer
{
    private readonly ChatClient _client;

    public OpenAISecurityAnalyzer()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        
        // Not: API Key eksikse hata vermemesi için kontrol ekleyelim
        if (string.IsNullOrEmpty(apiKey))
        {
            // Placeholder veya sessiz hata yönetimi
            apiKey = "MISSING_KEY";
        }

        _client = new ChatClient("gpt-4o-mini", apiKey);
    }

    public async Task<string> AnalyzeAsync(List<SecurityFinding> findings)
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
        {
            return "[!] OpenAI API Key bulunamadı. Lütfen 'OPENAI_API_KEY' çevre değişkenini ayarlayın.";
        }

        var prompt = BuildPrompt(findings);

        try
        {
            var response = await _client.CompleteChatAsync(prompt);
            return response.Value.Content[0].Text;
        }
        catch (Exception ex)
        {
            return $"[!] AI Analizi sırasında bir hata oluştu: {ex.Message}";
        }
    }

    private string BuildPrompt(List<SecurityFinding> findings)
    {
        var summary = string.Join("\n", findings.Select(f =>
            $"Port {f.Port} ({f.Service}) - Risk: {f.RiskLevel}"
        ));

        return $@"
You are a cybersecurity expert.

Analyze the following scan results and provide:
1. Overall security assessment
2. Main risks
3. Clear recommendations

Scan Results:
{summary}
";
    }
}
