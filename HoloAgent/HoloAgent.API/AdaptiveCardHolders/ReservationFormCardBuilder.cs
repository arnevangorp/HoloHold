using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 5: form to reserve a card (quantity, pickup date, remark)
    public static class ReservationFormCardBuilder
    {
        public static string Build(ReservationFormResponse response, Images images)
        {
            var form = response.ReservationForm;
            var card = form?.Card;
            if (card == null) return CardHelper.Build(new List<object?> { Text(response.Answer) });

            var today = DateTime.Today.ToString("yyyy-MM-dd");
            var tomorrow = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            var forWho = form!.CustomerId != null ? "als klant" : $"als gast ({form.GuestName})";

            var body = new List<object?> { Text($"Reserveer {card.Name}", size: "Large", weight: "Bolder") };
            body.AddRange(CardBlock(card.ImageUrl, images, card.Name, $"{card.SetName} · {card.Rarity}", card.Condition, card.Price, priceTitle: "Prijs per stuk"));
            body.Add(Text($"{card.Stock} op voorraad · je reserveert {forWho}", subtle: true, size: "Small", align: "Center", spacing: "Small"));
            body.AddRange(new object?[]
            {
                Text(response.Answer),
                new
                {
                    type = "Input.Number",
                    id = "quantity",
                    label = "Aantal",
                    min = 1,
                    max = Math.Max(1, card.Stock),
                    value = 1,
                    isRequired = true,
                    errorMessage = $"Kies tussen 1 en {card.Stock}."
                },
                new
                {
                    type = "Input.Date",
                    id = "pickupDate",
                    label = "Ophaaldatum",
                    min = today,
                    value = tomorrow,
                    isRequired = true,
                    errorMessage = "Kies een ophaaldatum vanaf vandaag."
                },
                new
                {
                    type = "Input.Text",
                    id = "remark",
                    label = "Opmerking (optioneel)",
                    placeholder = "Bv. graag in een toploader",
                    isMultiline = true
                }
            });

            var actions = new List<object>
            {
                // The inputs (quantity, pickupDate, remark) are added to this data automatically
                Button("Bevestig reservatie", new
                {
                    message = $"Bevestig mijn reservatie van {card.Name}",
                    action = "reserve",
                    cardId = card.Id,
                    customerId = form.CustomerId,
                    guestName = form.GuestName
                }, style: "positive"),
                Button("Annuleer", new { message = "Ik wil toch niet reserveren", action = "search" })
            };

            return CardHelper.Build(body, actions);
        }
    }
}
