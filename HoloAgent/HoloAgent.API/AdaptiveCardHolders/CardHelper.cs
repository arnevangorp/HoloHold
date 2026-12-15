using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Our own images (logo, banner, icons) are hosted in Azure Blob Storage.
    // Put the URL of the container in appsettings.json under "Images:BaseUrl".
    // Card images come from TCGdex (via the HoloHold API).
    public class Images
    {
        public string BaseUrl { get; set; } = string.Empty;

        // Without a BaseUrl (e.g. during development) a placeholder image is shown
        private string Url(string file, string placeholder) => string.IsNullOrWhiteSpace(BaseUrl)
            ? $"https://placehold.co/{placeholder}/png?text={Uri.EscapeDataString(file)}"
            : BaseUrl.TrimEnd('/') + "/" + file;

        public string Logo => Url("logo.png", "96x96");
        public string Banner => Url("banner.png", "600x150");
        public string CardPlaceholder => Url("card-placeholder.png", "245x337");
        public string Success => Url("icon-success.png", "64x64");
        public string Calendar => Url("icon-calendar.png", "64x64");
        public string Shop => Url("shop.jpg", "600x200");
    }

    public static class CardHelper
    {
        private static readonly CultureInfo Belgian = CultureInfo.GetCultureInfo("nl-BE");

        private static readonly JsonSerializerOptions Options = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static string Price(decimal amount) => "€ " + amount.ToString("0.00", Belgian);

        public static string Date(DateOnly date) => date.ToString("ddd d MMMM yyyy", Belgian);

        // "NearMint" -> "Near Mint", "LightPlayed" -> "Light Played"
        public static string Condition(string? condition)
        {
            if (string.IsNullOrWhiteSpace(condition)) return "";
            return string.Concat(condition.Select((c, i) => i > 0 && char.IsUpper(c) ? " " + c : c.ToString()));
        }

        public static object Text(string? text, string? size = null, string? weight = null, string? color = null,
            bool subtle = false, string? spacing = null, string? align = null) => new
        {
            type = "TextBlock",
            text = text ?? "",
            wrap = true,
            size,
            weight,
            color,
            isSubtle = subtle ? true : (bool?)null,
            spacing,
            horizontalAlignment = align
        };

        public static object Image(string? url, string altText, string? width = null, string? height = null,
            string? size = null, string? align = null) => new
        {
            type = "Image",
            url = string.IsNullOrWhiteSpace(url) ? "https://placehold.co/245x337/png?text=No+image" : url,
            altText,
            width,
            height,
            size,
            horizontalAlignment = align
        };

        public static object Facts(params (string Title, string? Value)[] facts) => new
        {
            type = "FactSet",
            spacing = "Small",
            facts = facts.Select(f => new { title = f.Title, value = f.Value ?? "" }).ToArray()
        };

        // data always has a "message": the React client shows it as the user's message.
        // The other fields ("action", "cardId", ...) tell the bot what to do.
        public static object Button(string title, object data, string? style = null) => new
        {
            type = "Action.Submit",
            title,
            style,
            data
        };

        public static object Columns(params object[] columns) => new { type = "ColumnSet", columns };

        public static object Column(string width, params object[] items) => new
        {
            type = "Column",
            width,
            verticalContentAlignment = "Center",
            items
        };

        public static object Container(object[] items, bool separator = false, string? style = null) => new
        {
            type = "Container",
            separator,
            spacing = "Medium",
            style,
            items
        };

        // Turns body + actions into a full Adaptive Card (version 1.5: supported by Teams and React)
        public static string Build(List<object> body, List<object>? actions = null)
        {
            var card = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.5",
                ["body"] = body
            };

            if (actions is { Count: > 0 })
            {
                card["actions"] = actions;
            }

            return JsonSerializer.Serialize(card, Options);
        }
    }
}
