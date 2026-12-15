using Bot.API.AdaptiveCardBuilders;
using Bot.API.CoreResponses;
using Bot.API.Models;
using Bot.Core;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly AgentChatService _agentChatService;
    private readonly AdaptiveCardService _cardService;

    public ChatController(AgentChatService agentChatService, AdaptiveCardService cardService)
    {
        _agentChatService = agentChatService;
        _cardService = cardService;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponseDto>> Post(ChatRequestDto request)
    {
        // Een ingediend formulier (Action.Submit) geven we als JSON door aan de agent
        string? bericht = request.Data is { ValueKind: JsonValueKind.Object } data
            ? $"[Formulier ingediend] {data.GetRawText()}"
            : request.Message;

        if (string.IsNullOrWhiteSpace(bericht))
        {
            return BadRequest("Message of Data is verplicht.");
        }

        var botReply = await _agentChatService.GetChatResponseAsync(request.SessionId, bericht);

        var botResponse = BotResponse.TryParse(botReply);
        if (botResponse == null)
        {
            return Ok(new ChatResponseDto { Type = "text", Reply = botReply });
        }

        var card = _cardService.Build(botResponse);
        if (card == null)
        {
            // Onbekend type: toon dan toch de tekst die de agent meegaf
            var tekst = string.Join("\n\n", new[] { botResponse.Answer, botResponse.Question }
                .Where(t => !string.IsNullOrWhiteSpace(t)));
            return Ok(new ChatResponseDto { Type = "text", Reply = tekst });
        }

        return Ok(new ChatResponseDto { Type = "card", Reply = card });
    }
}
