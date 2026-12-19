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
    private readonly Images _images;

    public ChatController(AgentChatService agentChatService, IConfiguration config)
    {
        _agentChatService = agentChatService;

        // Our own images (logo, banner, icons) in Azure Blob Storage, see appsettings.json
        _images = config.GetSection("Images").Get<Images>() ?? new Images();
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponseDto>> Post(ChatRequestDto request)
    {
        var userInput = BuildUserInput(request);

        if (string.IsNullOrWhiteSpace(userInput))
        {
            return BadRequest("Give a Message or Data.");
        }

        var botreply = await _agentChatService.GetChatResponseAsync(request.SessionId, userInput);
        var json = ExtractJson(botreply);

        // After the "Registreer" button the customer is registered: never show the form again
        var fromRegisterForm = IsAction(request, "register");

        string reply;
        string type = "card";

        // Check "reservationForm" and "reservations" before "card" and "reservation"
        if (HasKey(json, "reservationForm"))
        {
            reply = ReservationFormCardBuilder.Build(Deserialize<ReservationFormResponse>(json), _images);
        }
        else if (HasKey(json, "reservations"))
        {
            reply = ReservationsCardBuilder.Build(Deserialize<ReservationsResponse>(json), _images);
        }
        else if (HasKey(json, "reservation"))
        {
            reply = ReservationCardBuilder.Build(Deserialize<ReservationResponse>(json), _images);
        }
        else if (HasKey(json, "cards"))
        {
            reply = CardSearchCardBuilder.Build(Deserialize<CardSearchResponse>(json), _images);
        }
        else if (HasKey(json, "card"))
        {
            reply = CardDetailCardBuilder.Build(Deserialize<CardDetailResponse>(json), _images);
        }
        else if (HasKey(json, "registration") && !fromRegisterForm)
        {
            reply = RegistrationCardBuilder.Build(Deserialize<RegistrationResponse>(json), _images);
        }
        else if (HasKey(json, "sets"))
        {
            reply = SetsCardBuilder.Build(Deserialize<SetsResponse>(json), _images);
        }
        else if (HasKey(json, "welcome"))
        {
            reply = WelcomeCardBuilder.Build(Deserialize<WelcomeResponse>(json), _images);
        }
        else
        {
            // Normal text, or JSON without a card (only "answer" and "question"): show it as text
            reply = TextFromJson(json) ?? botreply;
            type = "text";
        }

        return Ok(new ChatResponseDto { Type = type, Reply = reply });
    }

    // True when the message comes from a button or form with this "action" (e.g. "register")
    private static bool IsAction(ChatRequestDto request, string action) =>
        request.Data is { ValueKind: JsonValueKind.Object } data
        && data.TryGetProperty("action", out var value)
        && value.ValueKind == JsonValueKind.String
        && value.GetString() == action;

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

    // {"answer": "...", "question": "..."} -> "answer\n\nquestion". Null when it's not such JSON.
    private static string? TextFromJson(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return null;

            var parts = new[] { "answer", "question" }
                .Select(key => doc.RootElement.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null)
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .ToList();

            return parts.Count > 0 ? string.Join("\n\n", parts) : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    // Web options: also reads numbers that the agent wrote as text ("price": "49.99")
    private static T Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, JsonSerializerOptions.Web)!;

    // The model sometimes puts text or ```json around its JSON anyway: take the part from the first { to the last }
    private static string ExtractJson(string botreply)
    {
        var start = botreply.IndexOf('{');
        var end = botreply.LastIndexOf('}');
        return start >= 0 && end > start ? botreply[start..(end + 1)] : botreply;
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
