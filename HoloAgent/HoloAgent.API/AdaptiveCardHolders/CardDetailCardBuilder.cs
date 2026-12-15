using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 3: all info of one card with a large image
    public static class CardDetailCardBuilder
    {
        public static string Build(BotResponse response, Images images)
        {
            var card = response.Card;
            if (card == null) return CardHelper.Build(new List<object> { Text(response.Answer) });

            var body = new List<object>
            {
                Text(response.Answer),
                Image(card.ImageUrl ?? images.CardPlaceholder, card.Name, width: "220px", align: "Center"),
                Text(card.Name, size: "Large", weight: "Bolder", align: "Center"),
                Text(Price(card.Price), size: "ExtraLarge", weight: "Bolder", color: "Accent", align: "Center", spacing: "None"),
                Facts(
                    ("Set", card.SetName),
                    ("Kaartnummer", card.CardNumber),
                    ("Zeldzaamheid", card.Rarity),
                    ("Conditie", Condition(card.Condition)),
                    ("Voorraad", card.Stock > 0 ? $"{card.Stock} op voorraad" : "Uitverkocht")),
                Text(response.Question, spacing: "Medium")
            };

            var actions = new List<object>();
            if (card.Stock > 0)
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
