using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 7: all reservations of a customer, with Change and Cancel per reservation
    public static class ReservationsCardBuilder
    {
        public static string Build(BotResponse response, Images images)
        {
            var body = new List<object>
            {
                Columns(
                    Column("auto", Image(images.Calendar, "Reservaties", width: "36px", height: "36px")),
                    Column("stretch", Text("Mijn reservaties", size: "Large", weight: "Bolder"))),
                Text(response.Answer)
            };

            var reservations = (response.Reservations ?? new()).OrderBy(r => r.PickupDate).ToList();
            if (reservations.Count == 0)
            {
                body.Add(Text("Je hebt nog geen reservaties.", subtle: true));
            }

            foreach (var reservation in reservations)
            {
                var cardNames = string.Join(", ", reservation.Lines.Select(l => l.Quantity > 1 ? $"{l.Quantity}× {l.CardName}" : l.CardName));
                var thumbnail = reservation.Lines.FirstOrDefault()?.CardImageUrl ?? images.CardPlaceholder;

                body.Add(Container(new object[]
                {
                    Columns(
                        Column("auto", Image(thumbnail, cardNames, width: "48px")),
                        Column("stretch",
                            Text($"{reservation.PickupCode} · {Price(reservation.TotalPrice)}", weight: "Bolder"),
                            Text(cardNames, spacing: "None"),
                            Text($"Ophalen {Date(reservation.PickupDate)}", subtle: true, size: "Small", spacing: "None"))),
                    new
                    {
                        type = "ActionSet",
                        actions = new object[]
                        {
                            Button("Wijzig", new { message = $"Ik wil reservatie {reservation.PickupCode} wijzigen", action = "change", pickupCode = reservation.PickupCode }),
                            Button("Annuleer", new { message = $"Ik wil reservatie {reservation.PickupCode} annuleren", action = "cancel", pickupCode = reservation.PickupCode }, style: "destructive")
                        }
                    }
                }, separator: true));
            }

            body.Add(Text(response.Question, spacing: "Medium"));

            var actions = new List<object>
            {
                Button("Nieuwe kaart zoeken", new { message = "Ik wil een kaart zoeken", action = "search" })
            };

            return CardHelper.Build(body, actions);
        }
    }
}
