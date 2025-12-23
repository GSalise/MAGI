using MAGI.Core;
using MAGI.Utils;
using MAGI.Models;
using Microsoft.AspNetCore.Mvc;

namespace MAGI.Controller;

[ApiController]
[Route("api/[controller]")]
public class CerebrasController : ControllerBase
{
    private readonly AgentService _agentService;
    private readonly ILogger<CerebrasController> _logger;

    public CerebrasController(AgentService agentService, ILogger<CerebrasController> logger)
    {
        _agentService = agentService;
        _logger = logger;
    }

    [HttpPost("chat")]
    public async Task<ActionResult<List<AgentResponse>>> Chat([FromBody] ChatRequest request)
    {
        try
        {
            var context = new ConversationContext();
            var responses = new List<AgentResponse>();
            
            foreach (var agent in _agentService.AllAgents)
            {
                var response = await agent.ProcessPrompt(request.UserPrompt, context);
                responses.Add(response);
            }
            
            return Ok(responses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error communicating with Cerebras");
            return StatusCode(500, new { error = "Failed to process request" });
        }
    }

    [HttpPost("chat/{agentName}")]
    public async Task<ActionResult<AgentResponse>> ChatWithAgent(
        [FromBody] ChatRequest request, 
        string agentName)
    {
        try
        {
            var context = new ConversationContext();
            var agent = _agentService.GetAgentByName(agentName);
            if (agent == null)
            {
                return NotFound(new {error = $"Agent {agentName} not found"});
            }
            var response = await agent.ProcessPrompt(request.UserPrompt, context);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error communicating with Cerebras");
            return StatusCode(500, new { error = "Failed to process request" });
        }
    }

    // NEW: Debug endpoint for all agents with responses
    [HttpPost("debug/chat")]
    public async Task<ActionResult<object>> DebugChatAll([FromBody] ChatRequest request)
    {
        try
        {
            var context = new ConversationContext();
            var debugResults = new List<object>();

            foreach (var agent in _agentService.AllAgents)
            {
                var messages = agent.GetMessagesForDebug(request.UserPrompt, context);
                var response = await agent.ProcessPrompt(request.UserPrompt, context);

                debugResults.Add(new
                {
                    agentName = agent.Name,
                    agentId = agent.AgentId,
                    role = agent.Role,
                    systemPrompt = agent.SystemPrompt,
                    messagesSent = messages.Select(m => new
                    {
                        role = m.Role,
                        content = m.Content,
                        agentId = m.AgentId,
                        createdAt = m.CreatedAt
                    }),
                    response = new
                    {
                        content = response.Content,
                        duration = response.Duration,
                        success = response.IsSuccessful(),
                        errorMessage = response.ErrorMessage
                    }
                });
            }

            return Ok(new
            {
                userPrompt = request.UserPrompt,
                totalAgents = debugResults.Count,
                agents = debugResults
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in debug chat");
            return StatusCode(500, new { error = "Failed to process debug request" });
        }
    }

    // Debug endpoint for single agent
    [HttpPost("debug/messages/{agentName}")]
    public ActionResult<object> DebugMessages(
        [FromBody] ChatRequest request,
        string agentName)
    {
        try
        {
            var context = new ConversationContext();
            var agent = _agentService.GetAgentByName(agentName);
            if (agent == null)
            {
                return NotFound(new { error = $"Agent {agentName} not found" });
            }

            var messages = agent.GetMessagesForDebug(request.UserPrompt, context);

            return Ok(new
            {
                agentName = agent.Name,
                agentId = agent.AgentId,
                role = agent.Role,
                systemPrompt = agent.SystemPrompt,
                messageCount = messages.Count,
                messages = messages.Select(m => new
                {
                    role = m.Role,
                    content = m.Content,
                    agentId = m.AgentId,
                    createdAt = m.CreatedAt
                })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting debug messages");
            return StatusCode(500, new { error = "Failed to get messages" });
        }
    }

    // NEW: Debug endpoint for single agent with response
    [HttpPost("debug/chat/{agentName}")]
    public async Task<ActionResult<object>> DebugChatSingle(
        [FromBody] ChatRequest request,
        string agentName)
    {
        try
        {
            var context = new ConversationContext();
            var agent = _agentService.GetAgentByName(agentName);
            if (agent == null)
            {
                return NotFound(new { error = $"Agent {agentName} not found" });
            }

            var messages = agent.GetMessagesForDebug(request.UserPrompt, context);
            var response = await agent.ProcessPrompt(request.UserPrompt, context);

            return Ok(new
            {
                agentName = agent.Name,
                agentId = agent.AgentId,
                role = agent.Role,
                systemPrompt = agent.SystemPrompt,
                messagesSent = messages.Select(m => new
                {
                    role = m.Role,
                    content = m.Content,
                    agentId = m.AgentId,
                    createdAt = m.CreatedAt
                }),
                response = new
                {
                    content = response.Content,
                    duration = response.Duration,
                    success = response.IsSuccessful(),
                    errorMessage = response.ErrorMessage,
                    createdAt = response.CreatedAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in debug chat for agent");
            return StatusCode(500, new { error = "Failed to process debug request" });
        }
    }
}