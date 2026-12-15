using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 6: one reservation (after creating or changing it, or looked up by pickup code).
    // Looks like a ticket: the pickup code big in the middle, then the cards and the total.
    public static class ReservationCardBuilder
    {
        public static string Build(ReservationResponse response, Images images)
        {
            var reservation = response.Reservation;
            if (reservation == null) return CardHelper.Build(new List<object?> { Text(response.Answer) });

            var body = new List<object?>
            {
                Header("Gereserveerd!", response.Answer, images.Success, style: "good"),

                // The ticket with the pickup code
                Container(new object?[]
                {
                    Text("OPHAALCODE", size: "Small", weight: "Bolder", subtle: true, align: "Center"),
                    Text(reservation.PickupCode, size: "ExtraLarge", weight: "Bolder", color: "Accent", align: "Center", spacing: "None"),
                    Text($"Ophalen op {Date(reservation.PickupDate)}", weight: "Bolder", align: "Center", spacing: "Small"),
                    Text("Toon deze code aan de kassa.", subtle: true, size: "Small", align: "Center", spacing: "None")
                }, style: "emphasis")
            };

            foreach (var line in reservation.Lines)
            {
                var name = line.Quantity > 1 ? $"{line.Quantity} × {line.CardName}" : line.CardName;
                body.Add(Container(new object?[]
                {
                    CardRow(line.CardImageUrl, images, name, null, line.CardCondition, line.PriceAtReservation,
                        priceNote: line.Quantity > 1 ? "per stuk" : null, imageWidth: "56px")
                }, separator: true));
            }

            body.Add(Container(new object?[]
            {
                Row("Op naam van", reservation.Name, spacing: "None"),
                reservation.DiscountPercentage > 0 ? Row("Korting", $"{reservation.DiscountPercentage:0.#}%") : null,
                string.IsNullOrWhiteSpace(reservation.Remark) ? null : Row("Opmerking", reservation.Remark),
                Row("Totaal", Price(reservation.TotalPrice), strong: true, spacing: "Medium")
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
