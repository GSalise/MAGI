namespace MAGI.Models;

public class ConversationContext ()
{
    public string ConversationId { get; set; } = Guid.NewGuid().ToString();
    public List<Message> History { get; set; } = new();
    public DateTime CreatedAt { get; set; }  = DateTime.Now;
    public string CurrentQuery { get; set; }

    public void AddMessageToHistory(Message message)
    {
        History.Add(message);
    }

    public int GetHistoryCount()
    {
        return History.Count;
    }

    public void ClearHistory()
    {
        History.Clear();
        CurrentQuery = string.Empty;
    }

    /*
     * Purpose: Provide the agent with the context of the conversation
     */
    public List<Message> GetHistoryForAgent(string systemPrompt, int totalMessages, string agentName)
    {
       
        var recentMessages = History
            .Where(message => message.Role is "user" or "agent")
            .OrderBy(message => message.CreatedAt)
            .TakeLast(totalMessages)
            .ToList();

        return recentMessages;
    }

    public override string ToString()
    {
        var historyStrings = History.Select(m => $"{m.CreatedAt:HH:mm:ss} [{m.Role}] {m.Content}");
        return $"Conversation ID: {ConversationId}\n" +
               $"Created At: {CreatedAt:yyyy-MM-dd HH:mm:ss}\n" +
               $"Current Query: {CurrentQuery}\n" +
               $"Message History:\n{string.Join("\n", historyStrings)}";
    }
}