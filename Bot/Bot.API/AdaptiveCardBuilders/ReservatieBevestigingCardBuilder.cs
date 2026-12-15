using Bot.API.CoreResponses;
using static Bot.API.AdaptiveCardBuilders.CardHelper;

namespace Bot.API.AdaptiveCardBuilders
{
    // Card 6: bevestiging na reserveren, wijzigen of annuleren, met ophaalcode
    public static class ReservatieBevestigingCardBuilder
    {
        public static string Build(BotResponse response, Afbeeldingen img)
        {
            var r = response.Reservatie;
            if (r == null) return Bouw(new List<object> { Tekst(response.Answer) });

            bool geannuleerd = string.Equals(r.Status, "Geannuleerd", StringComparison.OrdinalIgnoreCase);

            var body = new List<object>
            {
                new
                {
                    type = "Container",
                    style = geannuleerd ? "warning" : "good",
                    bleed = true,
                    items = new object[]
                    {
                        Kolommen(
                            Kolom("auto", Afbeelding(geannuleerd ? img.IconGeannuleerd : img.IconGelukt, r.Status, pixelWidth: 40, pixelHeight: 40)),
                            Kolom("stretch",
                                Tekst(geannuleerd ? "Reservatie geannuleerd" : "Gereserveerd!", size: "Large", weight: "Bolder"),
                                Tekst(response.Answer, spacing: "None")))
                    }
                },
                new
                {
                    type = "FactSet",
                    spacing = "Medium",
                    facts = new object[]
                    {
                        new { title = "Ophaalcode", value = r.Ophaalcode },
                        new { title = "Ophaaldatum", value = Datum(r.Ophaaldatum) },
                        new { title = "Status", value = r.Status },
                        new { title = "Totaal", value = Prijs(r.Totaal) }
                    }
                }
            };

            foreach (var lijn in r.Lijnen)
            {
                body.Add(Tekst($"{lijn.Aantal} × {lijn.KaartNaam} à {Prijs(lijn.PrijsBijReservatie)}", size: "Small"));
            }

            if (!geannuleerd)
            {
                body.Add(Afbeelding(img.Winkel, "De CardVault-winkel"));
                body.Add(Tekst("Toon je ophaalcode aan de kassa.", isSubtle: true, size: "Small"));
            }

            body.Add(Tekst(response.Question, spacing: "Medium"));

            var acties = new List<object> { Knop("Mijn reservaties", new { actie = "reservaties" }) };
            if (!geannuleerd)
                acties.Add(Knop("Annuleer deze reservatie", new { actie = "annuleer", reservatieId = r.Id }, style: "destructive"));

            return Bouw(body, acties);
        }
    }
}
