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
        var userInput = BuildUserInput(request);

        if (string.IsNullOrWhiteSpace(userInput))
        {
            return BadRequest("Give a Message or Data.");
        }

        var botReply = await _agentChatService.GetChatResponseAsync(request.SessionId, userInput);

        var botResponse = BotResponse.TryParse(botReply);
        if (botResponse == null)
        {
            return Ok(new ChatResponseDto { Type = "text", Reply = botReply });
        }

        var card = _cardService.Build(botResponse);
        if (card == null)
        {
            // Unknown type: show the text the agent gave
            var text = string.Join("\n\n", new[] { botResponse.Answer, botResponse.Question }
                .Where(t => !string.IsNullOrWhiteSpace(t)));
            return Ok(new ChatResponseDto { Type = "text", Reply = text });
        }

        return Ok(new ChatResponseDto { Type = "card", Reply = card });
    }

    // A clicked button or submitted form (Action.Submit) arrives in Data.
    // The agent gets the readable message plus the data as JSON on a separate line.
    private static string? BuildUserInput(ChatRequestDto request)
    {
        if (request.Data is not { ValueKind: JsonValueKind.Object } data)
        {
            return request.Message;
        }

        var message = request.Message;
        if (string.IsNullOrWhiteSpace(message) && data.TryGetProperty("message", out var dataMessage))
        {
            message = dataMessage.GetString();
        }

        return $"{message}\n[Form data] {data.GetRawText()}".Trim();
    }
}
