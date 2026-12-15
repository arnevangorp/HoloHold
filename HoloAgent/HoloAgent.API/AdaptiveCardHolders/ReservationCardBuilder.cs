using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 6: one reservation (after creating or changing it, or looked up by pickup code), with the pickup code
    public static class ReservationCardBuilder
    {
        public static string Build(ReservationResponse response, Images images)
        {
            var reservation = response.Reservation;
            if (reservation == null) return CardHelper.Build(new List<object?> { Text(response.Answer) });

            var body = new List<object?>
            {
                Container(new object?[]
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
                var name = line.Quantity > 1 ? $"{line.Quantity} × {line.CardName}" : line.CardName;
                body.Add(Container(
                    CardBlock(line.CardImageUrl, images, name, null, line.CardCondition, line.PriceAtReservation, priceTitle: "Prijs per stuk"),
                    separator: true));
            }

            body.Add(Container(new object?[]
            {
                Text($"Ophalen op {Date(reservation.PickupDate)} op naam van {reservation.Name}.", align: "Center"),
                Text(TotalText(reservation.TotalPrice, reservation.DiscountPercentage), size: "Large", weight: "Bolder", color: "Accent", align: "Center", spacing: "Small"),
                string.IsNullOrWhiteSpace(reservation.Remark) ? null : Text($"Opmerking: {reservation.Remark}", subtle: true, align: "Center", spacing: "Small")
            }, separator: true));

            body.Add(Image(images.Shop, "De HoloHold-winkel"));
            body.Add(Text(response.Question, spacing: "Medium"));

            var actions = new List<object>
            {
                Button("Wijzig", new { message = $"Ik wil reservatie {reservation.PickupCode} wijzigen", action = "change", pickupCode = reservation.PickupCode }),
                Button("Annuleer reservatie", new { message = $"Ik wil reservatie {reservation.PickupCode} annuleren", action = "cancel", pickupCode = reservation.PickupCode }, style: "destructive")
            };

            return CardHelper.Build(body, actions);
        }

        public static string TotalText(decimal total, decimal discountPercentage) => discountPercentage > 0
            ? $"Totaal {Price(total)} (met {discountPercentage:0.#}% korting)"
            : $"Totaal {Price(total)}";
    }
}
