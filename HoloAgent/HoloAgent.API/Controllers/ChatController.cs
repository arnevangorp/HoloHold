using HoloAgent.API.AdaptiveCardHolders;
using HoloAgent.API.CoreResponses;
using HoloAgent.API.Models;
using HoloHold.Core;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private AgentChatService _agentChatService;

    public ChatController(AgentChatService agentChatService)
    {
        _agentChatService = agentChatService;
    }

    [HttpPost]
    public async Task<IActionResult> Post(ChatRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var botreply = await _agentChatService.GetChatResponseAsync(request.SessionId, request.Message);
        botreply = RemoveCodeBlock(botreply);

        string reply;

        if (HasKey(botreply, "cards"))
        {
            var cardSearchResponse = JsonSerializer.Deserialize<CardSearchResponse>(botreply);
            reply = CardSearchCardBuilder.Build(cardSearchResponse!);
        }
        else
        {
            reply = botreply;
        }

        var response = new ChatResponseDto
        {
            Reply = reply
        };
        return Ok(response);
    }

    private bool HasKey(string result, string key)
    {
        try
        {
            using var doc = JsonDocument.Parse(result);
            return doc.RootElement.TryGetProperty(key, out _);
        }
        catch
        {
            return false;
        }
    }

    // The model sometimes wraps its JSON in ```json ... ``` anyway
    private string RemoveCodeBlock(string result)
    {
        var text = result.Trim();
        if (!text.StartsWith("```")) return result;

        var firstLineEnd = text.IndexOf('\n');
        var lastFence = text.LastIndexOf("```");
        if (firstLineEnd < 0 || lastFence <= firstLineEnd) return result;

        return text.Substring(firstLineEnd + 1, lastFence - firstLineEnd - 1).Trim();
    }
}
