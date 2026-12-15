using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 8: the sets in stock with the number of cards per set,
    // and a dropdown to show the cards of one set.
    public static class SetsCardBuilder
    {
        public static string Build(SetsResponse response, Images images)
        {
            var sets = response.Sets.OrderBy(s => s.SetName).ToList();
            var total = sets.Sum(s => s.CardCount);

            var body = new List<object?>
            {
                Header("Sets in voorraad", $"{sets.Count} sets · {total} kaarten", images.Logo),
                Text(response.Answer, spacing: "Medium")
            };

            foreach (var set in sets)
            {
                body.Add(Row(set.SetName, set.CardCount == 1 ? "1 kaart" : $"{set.CardCount} kaarten"));
            }

            if (sets.Count > 0)
            {
                // The chosen set is added to the data of the button as "set"
                body.Add(new
                {
                    type = "Input.ChoiceSet",
                    id = "set",
                    label = "Bekijk de kaarten van een set",
                    style = "compact",
                    value = sets[0].SetName,
                    spacing = "Medium",
                    choices = sets.Select(s => new { title = s.SetName, value = s.SetName }).ToArray()
                });
            }

            body.Add(Text(response.Question, spacing: "Medium"));

            var actions = new List<object>();
            if (sets.Count > 0)
            {
                actions.Add(Button("Toon kaarten", new { message = "Toon de kaarten uit deze set", action = "searchSet" }, style: "positive"));
            }

            return CardHelper.Build(body, actions);
        }
    }
}
