using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 7: all reservations of a customer. One block per reservation: pickup code and date,
    // small images of the cards, the total, and Change and Cancel.
    public static class ReservationsCardBuilder
    {
        public static string Build(ReservationsResponse response, Images images)
        {
            var reservations = response.Reservations.OrderBy(r => r.PickupDate).ToList();
            var subtitle = reservations.Count switch
            {
                0 => "Je hebt nog geen reservaties",
                1 => "1 reservatie",
                _ => $"{reservations.Count} reservaties"
            };

            var body = new List<object?>
            {
                Header("Mijn reservaties", subtitle, images.Calendar),
                Text(response.Answer, spacing: "Medium")
            };

            foreach (var reservation in reservations)
            {
                var cardNames = string.Join(", ", reservation.Lines.Select(l => l.Quantity > 1 ? $"{l.Quantity}× {l.CardName}" : l.CardName));

                body.Add(Container(new object?[]
                {
                    Columns(
                        Column("stretch", Text(reservation.PickupCode, size: "Medium", weight: "Bolder", color: "Accent")),
                        Column("auto", Text($"Ophalen {Date(reservation.PickupDate)}", subtle: true, size: "Small", align: "Right"))),
                    Thumbnails(reservation.Lines.Select(l => l.CardImageUrl), "Kaart"),
                    Text(cardNames, size: "Small", spacing: "Small"),
                    Row(reservation.DiscountPercentage > 0 ? $"Totaal (met {reservation.DiscountPercentage:0.#}% korting)" : "Totaal",
                        Price(reservation.TotalPrice), strong: true),
                    ActionSet(
                        Button("Wijzig", new { message = $"Ik wil reservatie {reservation.PickupCode} wijzigen", action = "change", pickupCode = reservation.PickupCode }),
                        Button("Annuleer", new { message = $"Ik wil reservatie {reservation.PickupCode} annuleren", action = "cancel", pickupCode = reservation.PickupCode }, style: "destructive"))
                }, style: "emphasis"));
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
