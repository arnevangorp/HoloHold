using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 3: all info of one card, same design as the search results but with a larger image
    public static class CardDetailCardBuilder
    {
        public static string Build(CardDetailResponse response, Images images)
        {
            var card = response.Card;
            if (card == null) return CardHelper.Build(new List<object?> { Text(response.Answer) });

            var stock = card.Stock > 0 ? $"{card.Stock} op voorraad" : "Uitverkocht";

            var body = new List<object?> { Text(response.Answer) };
            body.AddRange(CardBlock(card.ImageUrl, images, card.Name, $"{card.SetName} · {card.Rarity}", card.Condition, card.Price, imageWidth: "200px"));
            body.Add(Text($"Kaart {card.CardNumber} · {stock}", subtle: true, align: "Center", spacing: "Small"));
            body.Add(Text(response.Question, spacing: "Medium"));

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
