using Bot.Core.Models;
using System.Text.Json;

namespace Bot.API.CoreResponses
{
    // Het JSON-antwoord van de agent. Welke velden gevuld zijn hangt af van Type
    // (zie de instructies in Bot.Core/DependencyInjection.cs).
    public class BotResponse
    {
        public string Type { get; set; }
        public string? Answer { get; set; }
        public string? Question { get; set; }

        public List<KaartModel>? Kaarten { get; set; }
        public KaartModel? Kaart { get; set; }
        public int? KlantId { get; set; }
        public ReservatieModel? Reservatie { get; set; }
        public List<ReservatieModel>? Reservaties { get; set; }

        // Geeft null terug als het antwoord gewone tekst is in plaats van JSON met een "type".
        public static BotResponse? TryParse(string botReply)
        {
            var tekst = botReply.Trim();

            // Soms zet het model de JSON toch tussen ```json ... ```
            if (tekst.StartsWith("```"))
            {
                var start = tekst.IndexOf('{');
                var einde = tekst.LastIndexOf('}');
                if (start < 0 || einde <= start) return null;
                tekst = tekst[start..(einde + 1)];
            }

            if (!tekst.StartsWith("{")) return null;

            try
            {
                var response = JsonSerializer.Deserialize<BotResponse>(tekst, JsonSerializerOptions.Web);
                return string.IsNullOrWhiteSpace(response?.Type) ? null : response;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
