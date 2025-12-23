using System.Text;
using System.Text.Json;
using MAGI.Models;

namespace MAGI.Utils;

public class ApiHelper(HttpClient httpClient, IConfiguration configuration, ILogger<ApiHelper> logger)
{
    private readonly string _apiKey = configuration["Cerebras:ApiKey"]
                                      ?? throw new InvalidOperationException("ApiKey not found");
    private const string ApiUrl = "https://api.cerebras.ai/v1/chat/completions";
    private const string Model = "llama-3.3-70b";
    
    private void EnsureAuthorizationHeader()
    {
        if (!httpClient.DefaultRequestHeaders.Contains("Authorization"))
        {
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }
    }

    public async Task<string> CallCerebrasApiAsync(List<Message> messages)
    {
        EnsureAuthorizationHeader();

        var requestBody = new
        {
            model = Model,
            messages = messages.Select(m => new
            {
                role = m.Role,
                content = m.Content
            }),
            temperature = 0.7,
            max_tokens = 1024
        };

        var content = new StringContent(
            JsonSerializer.Serialize(requestBody),
            Encoding.UTF8,
            "application/json");

        try
        {
            logger.LogInformation("Calling Cerebras API with {MessageCount} messages", messages.Count);
            
            var response = await httpClient.PostAsync(ApiUrl, content);
            
            if (!response.IsSuccessStatusCode)
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                logger.LogError("API Error ({StatusCode}): {ErrorContent}", response.StatusCode, errorContent);
                throw new Exception($"API Error ({response.StatusCode}): {errorContent}");
            }

            string responseContent = await response.Content.ReadAsStringAsync();
            logger.LogInformation("Received response from Cerebras API");
            
            using JsonDocument doc = JsonDocument.Parse(responseContent);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;
        }
        catch (HttpRequestException e)
        {
            logger.LogError(e, "HTTP request failed");
            throw new Exception($"API Error: {e.Message}", e);
        }
        catch (JsonException e)
        {
            logger.LogError(e, "Failed to parse JSON response");
            throw new Exception($"JSON parsing error: {e.Message}", e);
        }
    }
}