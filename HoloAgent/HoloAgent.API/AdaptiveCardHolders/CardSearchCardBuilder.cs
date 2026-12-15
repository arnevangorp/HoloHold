using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 2: search results. Everything stacked under each other, so it fits in a narrow chat (React and Teams).
    public static class CardSearchCardBuilder
    {
        public static string Build(BotResponse response, Images images)
        {
            var body = new List<object> { Text(response.Answer, size: "Medium", weight: "Bolder") };

            var cards = response.Cards ?? new();
            bool firstCard = true;

            foreach (var card in cards)
            {
                body.Add(Container(new object[]
                {
                    // TCGdex cards are 245x337 (low quality), same ratio here
                    Image(card.ImageUrl ?? images.CardPlaceholder, card.Name, width: "120px", height: "165px", align: "Center"),
                    Text(card.Name, size: "Medium", weight: "Bolder", align: "Center"),
                    Text($"{card.SetName} · {card.Rarity}", subtle: true, spacing: "None", align: "Center"),
                    Facts(("Conditie", Condition(card.Condition)), ("Prijs", Price(card.Price))),
                    new
                    {
                        type = "ActionSet",
                        actions = new object[]
                        {
                            Button("Details", new { message = $"Details van {card.Name} ({card.SetName})", action = "details", cardId = card.Id }),
                            Button("Reserveer", new { message = $"Ik wil {card.Name} ({card.SetName}) reserveren", action = "startReserve", cardId = card.Id }, style: "positive")
                        }
                    }
                }, separator: !firstCard));

                firstCard = false;
            }

            body.Add(Text(response.Question, spacing: "Medium"));

            return CardHelper.Build(body);
        }
    }
}
