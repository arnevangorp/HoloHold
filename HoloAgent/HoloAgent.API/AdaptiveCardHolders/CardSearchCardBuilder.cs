using HoloAgent.API.CoreResponses;
using System.Globalization;
using System.Text.Json;

namespace HoloAgent.API.AdaptiveCardHolders
{
    public class CardSearchCardBuilder
    {
        public static string Build(CardSearchResponse response)
        {
            var body = new List<object>();

            body.Add(new
            {
                type = "TextBlock",
                text = response.Answer,
                wrap = true,
                weight = "Bolder",
                size = "Medium"
            });

            bool firstCard = true;
            foreach (var card in response.Cards)
            {
                // Everything stacked under each other, so it fits in a narrow chat (React and Teams)
                body.Add(new
                {
                    type = "Container",
                    separator = !firstCard,
                    spacing = "Medium",
                    items = new object[]
                    {
                        new
                        {
                            type = "Image",
                            // TCGdex cards are 245x337 (low quality), same ratio here
                            url = string.IsNullOrWhiteSpace(card.ImageUrl)
                                ? "https://placehold.co/245x337/png?text=No+image"
                                : card.ImageUrl,
                            altText = card.Name,
                            width = "120px",
                            height = "165px",
                            horizontalAlignment = "Center"
                        },
                        new
                        {
                            type = "TextBlock",
                            text = card.Name,
                            weight = "Bolder",
                            size = "Medium",
                            horizontalAlignment = "Center",
                            wrap = true
                        },
                        new
                        {
                            type = "TextBlock",
                            text = $"{card.SetName} · {card.Rarity}",
                            isSubtle = true,
                            spacing = "None",
                            horizontalAlignment = "Center",
                            wrap = true
                        },
                        new
                        {
                            type = "FactSet",
                            spacing = "Small",
                            facts = new object[]
                            {
                                new { title = "Condition", value = FormatCondition(card.Condition) },
                                new { title = "Price", value = "€ " + card.Price.ToString("0.00", CultureInfo.GetCultureInfo("nl-BE")) }
                            }
                        }
                    }
                });

                firstCard = false;
            }

            body.Add(new
            {
                type = "TextBlock",
                text = response.Question,
                wrap = true,
                spacing = "Medium"
            });

            var adaptiveCard = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.5",
                ["body"] = body
            };

            return JsonSerializer.Serialize(adaptiveCard, new JsonSerializerOptions());
        }

        // "NearMint" -> "Near Mint", "LightPlayed" -> "Light Played"
        private static string FormatCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition)) return "";
            return string.Concat(condition.Select((c, i) => i > 0 && char.IsUpper(c) ? " " + c : c.ToString()));
        }
    }
}
