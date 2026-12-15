using Bot.API.CoreResponses;
using static Bot.API.AdaptiveCardBuilders.CardHelper;

namespace Bot.API.AdaptiveCardBuilders
{
    // Card 7: overzicht van de reservaties van een klant, met Wijzig/Annuleer per open reservatie
    public static class ReservatiesCardBuilder
    {
        public static string Build(BotResponse response, Afbeeldingen img)
        {
            var body = new List<object>
            {
                Tekst("Mijn reservaties", size: "Large", weight: "Bolder"),
                Tekst(response.Answer)
            };

            var reservaties = (response.Reservaties ?? new()).OrderByDescending(r => r.Ophaaldatum).ToList();
            if (reservaties.Count == 0)
            {
                body.Add(Tekst("Je hebt nog geen reservaties.", isSubtle: true));
            }

            foreach (var r in reservaties)
            {
                var kaartNamen = string.Join(", ", r.Lijnen.Select(l => l.Aantal > 1 ? $"{l.Aantal}× {l.KaartNaam}" : l.KaartNaam));
                var miniatuur = r.Lijnen.FirstOrDefault()?.AfbeeldingUrl ?? img.KaartPlaceholder;
                bool aanpasbaar = r.Status is "Open" or "Klaar";

                var items = new List<object>
                {
                    Kolommen(
                        Kolom("auto", Afbeelding(miniatuur, kaartNamen, pixelWidth: 48)),
                        Kolom("stretch",
                            Tekst($"{r.Ophaalcode} · {kaartNamen}", weight: "Bolder"),
                            Tekst($"Ophalen {Datum(r.Ophaaldatum)} · {Prijs(r.Totaal)}", isSubtle: true, spacing: "None")),
                        Kolom("auto",
                            Afbeelding(img.Status(r.Status), r.Status, pixelWidth: 20, pixelHeight: 20),
                            Tekst(r.Status, size: "Small", spacing: "None")))
                };

                if (aanpasbaar)
                {
                    items.Add(new
                    {
                        type = "ActionSet",
                        actions = new object[]
                        {
                            Knop("Wijzig", new { actie = "wijzig", reservatieId = r.Id }),
                            Knop("Annuleer", new { actie = "annuleer", reservatieId = r.Id }, style: "destructive")
                        }
                    });
                }

                body.Add(new { type = "Container", separator = true, spacing = "Medium", items });
            }

            body.Add(Tekst(response.Question, spacing: "Medium"));

            return Bouw(body, new List<object> { Knop("Nieuwe kaart zoeken", new { actie = "zoek" }) });
        }
    }
}
