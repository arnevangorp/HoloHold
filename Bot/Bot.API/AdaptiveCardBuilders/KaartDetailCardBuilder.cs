using Bot.API.CoreResponses;
using static Bot.API.AdaptiveCardBuilders.CardHelper;

namespace Bot.API.AdaptiveCardBuilders
{
    // Card 3: alle info van één kaart met grote afbeelding
    public static class KaartDetailCardBuilder
    {
        public static string Build(BotResponse response, Afbeeldingen img)
        {
            var kaart = response.Kaart;
            if (kaart == null) return Bouw(new List<object> { Tekst(response.Answer) });

            var body = new List<object>
            {
                Tekst(response.Answer),
                Kolommen(
                    Kolom("auto", Afbeelding(kaart.AfbeeldingUrl ?? img.KaartPlaceholder, kaart.Naam, pixelWidth: 180)),
                    Kolom("stretch",
                        Tekst(kaart.Naam, size: "Large", weight: "Bolder"),
                        new
                        {
                            type = "FactSet",
                            facts = new object[]
                            {
                                new { title = "Set", value = kaart.SetNaam },
                                new { title = "Zeldzaamheid", value = kaart.Zeldzaamheid },
                                new { title = "Conditie", value = kaart.Conditie },
                                new { title = "Voorraad", value = kaart.Voorraad.ToString() }
                            }
                        },
                        Kolommen(
                            Kolom("auto", Afbeelding(img.Conditie(kaart.Conditie), kaart.Conditie, pixelWidth: 24, pixelHeight: 24)),
                            Kolom("stretch", Tekst(Prijs(kaart.Prijs), size: "ExtraLarge", weight: "Bolder", color: "Accent"))))),
                Tekst(response.Question, spacing: "Medium")
            };

            var acties = new List<object>();
            if (kaart.Voorraad > 0 && kaart.IsTeKoop)
                acties.Add(Knop("Reserveer", new { actie = "kies", kaartId = kaart.Id }, style: "positive"));
            acties.Add(Knop("Andere kaart zoeken", new { actie = "zoek" }));

            return Bouw(body, acties);
        }
    }
}
