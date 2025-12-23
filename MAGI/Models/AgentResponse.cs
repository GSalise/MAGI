namespace MAGI.Models;

public class AgentResponse(
    string agentId,
    string agentName,
    string content,
    DateTime createdAt,
    TimeSpan duration,
    bool success,
    string? errorMessage)
{
    public string AgentId { get; set; } = agentId;
    public string AgentName { get; set; } = agentName;
    public string Content { get; set; } = content;
    public DateTime CreatedAt { get;} = createdAt;
    public TimeSpan Duration { get; set; } = duration;
    private bool Success { get; set; } = success;
    public string? ErrorMessage  { get; set; } = errorMessage;

    public bool IsSuccessful()
    {
        return Success;
    }

    public override string ToString()
    {
        return $"Agent ID: {AgentId}\n" +
               $"Agent Name: {AgentName}\n" +
               $"Content: {Content}\n" +
               $"CreatedAt: {CreatedAt:yyyy-MM-dd HH:mm:ss}\n" +
               $"Duration: {Duration.TotalSeconds:F2}s\n" +
               $"Success: {Success}\n" +
               (ErrorMessage != null ? $"Error: {ErrorMessage}\n" : "");
    }
}