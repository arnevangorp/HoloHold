using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 3: all info of one card: large image on the left, name, price and facts on the right
    public static class CardDetailCardBuilder
    {
        public static string Build(CardDetailResponse response, Images images)
        {
            var card = response.Card;
            if (card == null) return CardHelper.Build(new List<object?> { Text(response.Answer) });

            var inStock = card.Stock > 0;
            var imageUrl = string.IsNullOrWhiteSpace(card.ImageUrl) ? images.CardPlaceholder : card.ImageUrl;

            var body = new List<object?>
            {
                Text(response.Answer),
                Columns(
                    Column("auto", Image(imageUrl, card.Name, width: "150px", height: "206px")),
                    Column("stretch",
                        Text(card.Name, size: "Large", weight: "Bolder"),
                        Text($"{card.SetName} · {card.Rarity}", subtle: true, spacing: "None"),
                        ConditionLabel(card.Condition, spacing: "Small"),
                        Text(Price(card.Price), size: "ExtraLarge", weight: "Bolder", color: "Accent", spacing: "Small"),
                        Text(inStock ? $"{card.Stock} op voorraad" : "Uitverkocht",
                            weight: "Bolder", size: "Small", color: inStock ? "Good" : "Attention", spacing: "None"),
                        Row("Kaartnummer", card.CardNumber, spacing: "Medium"),
                        Row("Set", card.SetName))),
                Text(response.Question, spacing: "Medium")
            };

            var actions = new List<object>();
            if (inStock)
            {
                actions.Add(Button("Reserveer",
                    new { message = $"Ik wil {card.Name} ({card.SetName}) reserveren", action = "startReserve", cardId = card.Id },
                    style: "positive"));
            }
            actions.Add(Button("Andere kaart zoeken", new { message = "Ik wil een andere kaart zoeken", action = "search" }));

            return CardHelper.Build(body, actions);
        }
    }
}
