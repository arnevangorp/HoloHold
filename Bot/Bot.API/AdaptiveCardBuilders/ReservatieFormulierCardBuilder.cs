using Bot.API.CoreResponses;
using static Bot.API.AdaptiveCardBuilders.CardHelper;

namespace Bot.API.AdaptiveCardBuilders
{
    // Card 5: formulier om een kaart te reserveren (aantal, ophaaldatum, opmerking)
    public static class ReservatieFormulierCardBuilder
    {
        public static string Build(BotResponse response, Afbeeldingen img)
        {
            var kaart = response.Kaart;
            if (kaart == null || response.KlantId == null) return Bouw(new List<object> { Tekst(response.Answer) });

            var morgen = DateTime.Today.AddDays(1);

            var body = new List<object>
            {
                Kolommen(
                    Kolom("auto", Afbeelding(kaart.AfbeeldingUrl ?? img.KaartPlaceholder, kaart.Naam, pixelWidth: 100)),
                    Kolom("stretch",
                        Tekst($"Reservatie: {kaart.Naam}", size: "Medium", weight: "Bolder"),
                        Tekst($"{kaart.Conditie} · {Prijs(kaart.Prijs)} per stuk", isSubtle: true),
                        Tekst($"{kaart.Voorraad} op voorraad", size: "Small"))),
                Tekst(response.Answer),
                new
                {
                    type = "Input.Number",
                    id = "aantal",
                    label = "Aantal",
                    min = 1,
                    max = Math.Max(1, kaart.Voorraad),
                    value = 1,
                    isRequired = true,
                    errorMessage = $"Kies tussen 1 en {kaart.Voorraad}."
                },
                new
                {
                    type = "Input.Date",
                    id = "ophaaldatum",
                    label = "Ophaaldatum",
                    min = morgen.ToString("yyyy-MM-dd"),
                    value = morgen.ToString("yyyy-MM-dd"),
                    isRequired = true,
                    errorMessage = "Kies een ophaaldatum."
                },
                new
                {
                    type = "Input.Text",
                    id = "opmerking",
                    label = "Opmerking (optioneel)",
                    placeholder = "Bv. graag in een toploader",
                    isMultiline = true
                }
            };

            var acties = new List<object>
            {
                Knop("Bevestig reservatie", new { actie = "reserveer", kaartId = kaart.Id, klantId = response.KlantId }, style: "positive"),
                Knop("Annuleer", new { actie = "zoek" })
            };

            return Bouw(body, acties);
        }
    }
}
