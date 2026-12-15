using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 6: one reservation (after creating or changing it, or looked up by pickup code), with the pickup code
    public static class ReservationCardBuilder
    {
        public static string Build(BotResponse response, Images images)
        {
            var reservation = response.Reservation;
            if (reservation == null) return CardHelper.Build(new List<object> { Text(response.Answer) });

            var body = new List<object>
            {
                Container(new object[]
                {
                    Columns(
                        Column("auto", Image(images.Success, "Gelukt", width: "40px", height: "40px")),
                        Column("stretch",
                            Text("Je reservatie", size: "Large", weight: "Bolder"),
                            Text(response.Answer, spacing: "None")))
                }, style: "emphasis"),
                Text("Ophaalcode", subtle: true, align: "Center", spacing: "Medium"),
                Text(reservation.PickupCode, size: "ExtraLarge", weight: "Bolder", color: "Accent", align: "Center", spacing: "None"),
                Text("Toon deze code aan de kassa.", subtle: true, size: "Small", align: "Center", spacing: "None")
            };

            foreach (var line in reservation.Lines)
            {
                body.Add(Columns(
                    Column("auto", Image(line.CardImageUrl ?? images.CardPlaceholder, line.CardName, width: "48px")),
                    Column("stretch",
                        Text($"{line.Quantity} × {line.CardName}", weight: "Bolder"),
                        Text($"{Condition(line.CardCondition)} · {Price(line.PriceAtReservation)} per stuk", subtle: true, spacing: "None"))));
            }

            body.Add(Facts(
                ("Naam", reservation.Name),
                ("Ophalen", Date(reservation.PickupDate)),
                ("Korting", reservation.DiscountPercentage > 0 ? $"{reservation.DiscountPercentage:0.#}%" : "Geen"),
                ("Totaal", Price(reservation.TotalPrice)),
                ("Opmerking", string.IsNullOrWhiteSpace(reservation.Remark) ? "-" : reservation.Remark)));

            body.Add(Image(images.Shop, "De HoloHold-winkel"));
            body.Add(Text(response.Question, spacing: "Medium"));

            var actions = new List<object>
            {
                Button("Wijzig", new { message = $"Ik wil reservatie {reservation.PickupCode} wijzigen", action = "change", pickupCode = reservation.PickupCode }),
                Button("Annuleer reservatie", new { message = $"Ik wil reservatie {reservation.PickupCode} annuleren", action = "cancel", pickupCode = reservation.PickupCode }, style: "destructive")
            };

            return CardHelper.Build(body, actions);
        }
    }
}
