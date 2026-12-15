using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 7: all reservations of a customer, with Change and Cancel per reservation
    public static class ReservationsCardBuilder
    {
        public static string Build(ReservationsResponse response, Images images)
        {
            var body = new List<object?>
            {
                Columns(
                    Column("auto", Image(images.Calendar, "Reservaties", width: "36px", height: "36px")),
                    Column("stretch", Text("Mijn reservaties", size: "Large", weight: "Bolder"))),
                Text(response.Answer)
            };

            var reservations = response.Reservations.OrderBy(r => r.PickupDate).ToList();
            if (reservations.Count == 0)
            {
                body.Add(Text("Je hebt nog geen reservaties.", subtle: true));
            }

            foreach (var reservation in reservations)
            {
                var items = new List<object?>
                {
                    Text(reservation.PickupCode, size: "Large", weight: "Bolder", color: "Accent", align: "Center"),
                    Text($"Ophalen op {Date(reservation.PickupDate)}", subtle: true, align: "Center", spacing: "None")
                };

                // Same card design as everywhere, a bit smaller
                foreach (var line in reservation.Lines)
                {
                    var name = line.Quantity > 1 ? $"{line.Quantity} × {line.CardName}" : line.CardName;
                    items.AddRange(CardBlock(line.CardImageUrl, images, name, null, line.CardCondition, line.PriceAtReservation,
                        priceTitle: "Prijs per stuk", imageWidth: "90px"));
                }

                items.Add(Text(ReservationCardBuilder.TotalText(reservation.TotalPrice, reservation.DiscountPercentage),
                    weight: "Bolder", align: "Center", spacing: "Medium"));
                items.Add(new
                {
                    type = "ActionSet",
                    actions = new object[]
                    {
                        Button("Wijzig", new { message = $"Ik wil reservatie {reservation.PickupCode} wijzigen", action = "change", pickupCode = reservation.PickupCode }),
                        Button("Annuleer", new { message = $"Ik wil reservatie {reservation.PickupCode} annuleren", action = "cancel", pickupCode = reservation.PickupCode }, style: "destructive")
                    }
                });

                body.Add(Container(items.ToArray(), separator: true));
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
