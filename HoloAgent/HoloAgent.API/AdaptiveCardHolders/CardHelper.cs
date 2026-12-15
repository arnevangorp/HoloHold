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

        // Without a BaseUrl (e.g. during development) our own images are left out of the cards
        private string? Url(string file) => string.IsNullOrWhiteSpace(BaseUrl)
            ? null
            : BaseUrl.TrimEnd('/') + "/" + file;

        public string? Logo => Url("logo.png");
        public string? Banner => Url("banner.png");
        public string? Success => Url("icon-success.png");
        public string? Calendar => Url("icon-calendar.png");
        public string? Shop => Url("shop.jpg");

        // Shown when TCGdex has no image for a card
        public string CardPlaceholder => Url("card-placeholder.png") ?? "https://placehold.co/245x337/png?text=No+image";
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

        // Returns null without a url: the image is then left out of the card
        public static object? Image(string? url, string altText, string? width = null, string? height = null,
            string? size = null, string? align = null) => string.IsNullOrWhiteSpace(url) ? null : new
        {
            type = "Image",
            url,
            altText,
            width,
            height,
            size,
            horizontalAlignment = align
        };

        // The design of one Pokémon card, used in every card that shows cards:
        // image in the middle, name, "set · rarity", and condition and price under it.
        public static object[] CardBlock(string? imageUrl, Images images, string name, string? subtitle,
            string? condition, decimal price, string priceTitle = "Prijs", string imageWidth = "120px")
        {
            // TCGdex cards are 245x337, keep the same ratio
            var width = int.Parse(imageWidth.Replace("px", ""));
            var height = $"{Math.Round(width * 337.0 / 245)}px";

            return Items(
                Image(string.IsNullOrWhiteSpace(imageUrl) ? images.CardPlaceholder : imageUrl, name, width: imageWidth, height: height, align: "Center"),
                Text(name, size: "Medium", weight: "Bolder", align: "Center"),
                string.IsNullOrWhiteSpace(subtitle) ? null : Text(subtitle, subtle: true, spacing: "None", align: "Center"),
                Facts(("Conditie", Condition(condition)), (priceTitle, Price(price))));
        }

        // Leaves out the parts that are null (e.g. an image without url)
        public static object[] Items(params object?[] items) => items.Where(i => i != null).Select(i => i!).ToArray();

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

        // A column without items (e.g. only an image without url) is left out
        public static object Columns(params object?[] columns) => new { type = "ColumnSet", columns = Items(columns) };

        public static object? Column(string width, params object?[] items)
        {
            var columnItems = Items(items);
            return columnItems.Length == 0 ? null : new
            {
                type = "Column",
                width,
                verticalContentAlignment = "Center",
                items = columnItems
            };
        }

        public static object Container(object?[] items, bool separator = false, string? style = null) => new
        {
            type = "Container",
            separator,
            spacing = "Medium",
            style,
            items = Items(items)
        };

        // Turns body + actions into a full Adaptive Card (version 1.5: supported by Teams and React)
        public static string Build(List<object?> body, List<object>? actions = null)
        {
            var card = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.5",
                ["body"] = Items(body.ToArray())
            };

            if (actions is { Count: > 0 })
            {
                card["actions"] = actions;
            }

            return JsonSerializer.Serialize(card, Options);
        }
    }
}
