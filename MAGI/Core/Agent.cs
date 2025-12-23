using MAGI.Models;
using MAGI.Utils;

namespace MAGI.Core;

public class Agent (string name, string role, string systemPrompt, ApiHelper apiHelper)
{
    public string AgentId { get; } = Guid.NewGuid().ToString();
    public string Name { get; } =  name;
    public string Role  { get; }  = role;
    public string SystemPrompt { get; } = systemPrompt;
    private readonly ApiHelper _apiHelper = apiHelper;

    public async Task<AgentResponse> ProcessPrompt(string userQuery, ConversationContext context)
    {
        var startTime = DateTime.Now;

        try
        {
            var messages = GetMessages(userQuery, context);

            string apiResponse = await _apiHelper.CallCerebrasApiAsync(messages);
            ValidateResponse(apiResponse);
            var agentResponse = new AgentResponse(AgentId, Name, apiResponse, startTime, DateTime.Now - startTime, true,
                null);

            return agentResponse;

        }
        catch (Exception e)
        {
            return new AgentResponse(AgentId, Name, "Something went wrong, please try again later or report the error.", startTime, DateTime.Now - startTime, false,
                e.Message);
        }
    }

    // NEW: Public method for debugging
    public List<Message> GetMessagesForDebug(string userQuery, ConversationContext context)
    {
        return GetMessages(userQuery, context);
    }

    private List<Message> GetMessages(string userQuery, ConversationContext context)
    {
        // Initialize with system prompt
        var messages = new List<Message>
        {
            new Message("system", SystemPrompt, AgentId)
        };

        try
        {
            // Try to get history - handle null safely
            var history = context.GetHistoryForAgent(SystemPrompt, 10, Name);
            if (history != null && history.Count > 0)
            {
                // Skip system prompt if already in history
                var historyMessages = history.Where(m => m.Role != "system").ToList();
                messages.AddRange(historyMessages);
            }
        }
        catch
        {
            // If GetHistoryForAgent fails, continue with just system prompt
        }

        // Add current user query
        var lastMessage = messages.LastOrDefault();
        if (lastMessage == null || lastMessage.Content != userQuery)
        {
            messages.Add(new Message("user", userQuery, AgentId));
        }
        
        return messages;
    }
    
    private void ValidateResponse(string response)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            throw new Exception("Agent returned empty response");
        }
        
        if (response.Length < 10)
        {
            Console.WriteLine($"Warning: {Name} returned very short response");
        }
    }
}