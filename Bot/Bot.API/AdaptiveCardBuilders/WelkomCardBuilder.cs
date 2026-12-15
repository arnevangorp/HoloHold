using Bot.API.CoreResponses;
using static Bot.API.AdaptiveCardBuilders.CardHelper;

namespace Bot.API.AdaptiveCardBuilders
{
    // Card 1: welkom met banner, logo en snelknoppen
    public static class WelkomCardBuilder
    {
        public static string Build(BotResponse response, Afbeeldingen img)
        {
            var body = new List<object>
            {
                Afbeelding(img.Banner, "CardVault banner"),
                Kolommen(
                    Kolom("auto", Afbeelding(img.Logo, "CardVault logo", pixelWidth: 48, pixelHeight: 48)),
                    Kolom("stretch",
                        Tekst("Welkom bij CardVault", size: "Large", weight: "Bolder"),
                        Tekst("Pokémon-kaarten zoeken en reserveren", isSubtle: true, spacing: "None"))),
                Tekst(response.Answer, spacing: "Medium"),
                Tekst(response.Question, isSubtle: true)
            };

            var acties = new List<object>
            {
                Knop("Zoek een kaart", new { actie = "zoek" }, style: "positive"),
                Knop("Mijn reservaties", new { actie = "reservaties" }),
                Knop("Sets in voorraad", new { actie = "sets" })
            };

            return Bouw(body, acties);
        }
    }
}
