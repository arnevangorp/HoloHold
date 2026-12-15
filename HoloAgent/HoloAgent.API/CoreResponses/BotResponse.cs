using HoloHold.Core.Models;
using System.Text.Json;

namespace HoloAgent.API.CoreResponses
{
    // The JSON answer of the agent. Which fields are filled depends on Type
    // (see the instructions in HoloHold.Core/DependencyInjection.cs).
    public class BotResponse
    {
        public string Type { get; set; } = string.Empty;
        public string? Answer { get; set; }
        public string? Question { get; set; }

        public List<CardSearchResultModel>? Cards { get; set; }
        public CardDetailModel? Card { get; set; }
        public int? CustomerId { get; set; }
        public string? GuestName { get; set; }
        public ReservationModel? Reservation { get; set; }
        public List<ReservationModel>? Reservations { get; set; }

        // Returns null when the answer is normal text instead of JSON with a "type".
        public static BotResponse? TryParse(string botReply)
        {
            var text = botReply.Trim();

            // The model sometimes wraps its JSON in ```json ... ``` anyway
            if (text.StartsWith("```"))
            {
                var start = text.IndexOf('{');
                var end = text.LastIndexOf('}');
                if (start < 0 || end <= start) return null;
                text = text[start..(end + 1)];
            }

            if (!text.StartsWith('{')) return null;

            try
            {
                var response = JsonSerializer.Deserialize<BotResponse>(text, JsonSerializerOptions.Web);
                return string.IsNullOrWhiteSpace(response?.Type) ? null : response;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
