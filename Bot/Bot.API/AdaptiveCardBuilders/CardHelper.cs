using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bot.API.AdaptiveCardBuilders
{
    // Eigen afbeeldingen (logo, banner, iconen) staan in Azure Blob Storage.
    // Zet de URL van de container in appsettings.json onder "Afbeeldingen:BaseUrl".
    public class Afbeeldingen
    {
        public string BaseUrl { get; set; } = "";

        private string Url(string bestand) => BaseUrl.TrimEnd('/') + "/" + bestand;

        public string Logo => Url("logo.png");
        public string Banner => Url("banner.png");
        public string KaartPlaceholder => Url("kaart-placeholder.png");
        public string IconGelukt => Url("icon-gelukt.png");
        public string IconGeannuleerd => Url("icon-geannuleerd.png");
        public string Winkel => Url("winkel.jpg");

        public string Conditie(string? conditie) => (conditie ?? "").ToLowerInvariant() switch
        {
            "mint" => Url("conditie-mint.png"),
            "near mint" => Url("conditie-near-mint.png"),
            "excellent" => Url("conditie-excellent.png"),
            _ => Url("conditie-played.png")
        };

        public string Status(string? status) => (status ?? "").ToLowerInvariant() switch
        {
            "klaar" => Url("status-klaar.png"),
            "afgehaald" => Url("status-afgehaald.png"),
            "geannuleerd" => Url("status-geannuleerd.png"),
            _ => Url("status-open.png")
        };
    }

    public static class CardHelper
    {
        private static readonly CultureInfo Belgisch = new("nl-BE");

        private static readonly JsonSerializerOptions Opties = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static string Prijs(decimal bedrag) => bedrag.ToString("C", Belgisch);

        public static string Datum(DateTime datum) => datum.ToString("ddd d MMMM yyyy", Belgisch);

        public static object Tekst(string? tekst, string? size = null, string? weight = null,
            string? color = null, bool isSubtle = false, string? spacing = null) => new
        {
            type = "TextBlock",
            text = tekst ?? "",
            wrap = true,
            size,
            weight,
            color,
            isSubtle = isSubtle ? true : (bool?)null,
            spacing
        };

        public static object Afbeelding(string url, string altText, string? size = null,
            int? pixelWidth = null, int? pixelHeight = null) => new
        {
            type = "Image",
            url,
            altText,
            size,
            pixelWidth,
            pixelHeight
        };

        public static object Knop(string titel, object data, string? style = null) => new
        {
            type = "Action.Submit",
            title = titel,
            style,
            data
        };

        public static object Kolommen(params object[] kolommen) => new { type = "ColumnSet", columns = kolommen };

        public static object Kolom(string width, params object[] items) => new
        {
            type = "Column",
            width,
            verticalContentAlignment = "Center",
            items
        };

        // Maakt van body + acties een volledige adaptive card (versie 1.5, ondersteund door Teams)
        public static string Bouw(List<object> body, List<object>? actions = null)
        {
            var card = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.5",
                ["body"] = body
            };
            if (actions is { Count: > 0 }) card["actions"] = actions;

            return JsonSerializer.Serialize(card, Opties);
        }
    }
}
