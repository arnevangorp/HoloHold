using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 2: search results. One compact row per card (image left, info right) with its own buttons,
    // so 5 results still fit on one screen in React and Teams.
    public static class CardSearchCardBuilder
    {
        public static string Build(CardSearchResponse response, Images images)
        {
            var count = response.Cards.Count;
            var body = new List<object?>
            {
                Header(count == 1 ? "1 kaart gevonden" : $"{count} kaarten gevonden", response.Answer)
            };

            foreach (var card in response.Cards)
            {
                body.Add(Container(new object?[]
                {
                    CardRow(card.ImageUrl, images, card.Name, $"{card.SetName} · {card.Rarity}", card.Condition, card.Price),
                    ActionSet(
                        Button("Details", new { message = $"Details van {card.Name} ({card.SetName})", action = "details", cardId = card.Id }),
                        Button("Reserveer", new { message = $"Ik wil {card.Name} ({card.SetName}) reserveren", action = "startReserve", cardId = card.Id }, style: "positive"))
                }, separator: true));
            }

            body.Add(Text(response.Question, spacing: "Medium"));

            return CardHelper.Build(body);
        }
    }
}
