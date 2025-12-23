namespace MAGI.Models;

public class Message(string role, string context, string? agentId)
{
    public string Role { get; set; } = role;
    public string Content { get; set; } = context;
    public DateTime CreatedAt { get; } = DateTime.Now;
    public string? AgentId { get; set; } = agentId;
}