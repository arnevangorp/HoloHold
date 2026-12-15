using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 2: search results. Everything stacked under each other, so it fits in a narrow chat (React and Teams).
    public static class CardSearchCardBuilder
    {
        public static string Build(CardSearchResponse response, Images images)
        {
            var body = new List<object?> { Text(response.Answer, size: "Medium", weight: "Bolder") };

            bool firstCard = true;
            foreach (var card in response.Cards)
            {
                var items = CardBlock(card.ImageUrl, images, card.Name, $"{card.SetName} · {card.Rarity}", card.Condition, card.Price)
                    .Append(new
                    {
                        type = "ActionSet",
                        actions = new object[]
                        {
                            Button("Details", new { message = $"Details van {card.Name} ({card.SetName})", action = "details", cardId = card.Id }),
                            Button("Reserveer", new { message = $"Ik wil {card.Name} ({card.SetName}) reserveren", action = "startReserve", cardId = card.Id }, style: "positive")
                        }
                    })
                    .ToArray();

                body.Add(Container(items, separator: !firstCard));
                firstCard = false;
            }

            body.Add(Text(response.Question, spacing: "Medium"));

            return CardHelper.Build(body);
        }
    }
}
