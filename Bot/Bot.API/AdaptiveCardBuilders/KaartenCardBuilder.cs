using Bot.API.CoreResponses;
using static Bot.API.AdaptiveCardBuilders.CardHelper;

namespace Bot.API.AdaptiveCardBuilders
{
    // Card 2: zoekresultaten, één rij per kaart met kleine afbeelding en knoppen
    public static class KaartenCardBuilder
    {
        public static string Build(BotResponse response, Afbeeldingen img)
        {
            var body = new List<object> { Tekst(response.Answer, size: "Medium", weight: "Bolder") };

            var kaarten = response.Kaarten ?? new();
            if (kaarten.Count == 0)
            {
                body.Add(Tekst("Geen kaarten gevonden.", isSubtle: true));
            }

            bool eerste = true;
            foreach (var kaart in kaarten)
            {
                body.Add(new
                {
                    type = "Container",
                    separator = !eerste,
                    spacing = "Medium",
                    items = new object[]
                    {
                        Kolommen(
                            Kolom("auto", Afbeelding(kaart.AfbeeldingUrl ?? img.KaartPlaceholder, kaart.Naam, pixelWidth: 72)),
                            Kolom("stretch",
                                Tekst(kaart.Naam, weight: "Bolder"),
                                Tekst($"{kaart.SetNaam} · {kaart.Zeldzaamheid}", isSubtle: true, spacing: "None"),
                                Kolommen(
                                    Kolom("auto", Afbeelding(img.Conditie(kaart.Conditie), kaart.Conditie, pixelWidth: 16, pixelHeight: 16)),
                                    Kolom("stretch", Tekst($"{kaart.Conditie} · {kaart.Voorraad} op voorraad", size: "Small"))),
                                Tekst(Prijs(kaart.Prijs), size: "Medium", weight: "Bolder", color: "Accent")))
                    },
                    selectAction = Knop("Details", new { actie = "details", kaartId = kaart.Id })
                });
                eerste = false;
            }

            body.Add(Tekst(response.Question, spacing: "Medium"));

            // Knoppen per kaart (max. 5 acties, anders wordt de card te druk)
            var acties = kaarten
                .Where(k => k.Voorraad > 0)
                .Take(5)
                .Select(k => Knop($"Reserveer {k.Naam} ({k.Conditie})", new { actie = "kies", kaartId = k.Id }))
                .ToList();

            return Bouw(body, acties);
        }
    }
}
