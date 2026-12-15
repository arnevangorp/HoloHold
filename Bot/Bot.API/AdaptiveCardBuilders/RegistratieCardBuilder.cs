using Bot.API.CoreResponses;
using static Bot.API.AdaptiveCardBuilders.CardHelper;

namespace Bot.API.AdaptiveCardBuilders
{
    // Card 4: formulier om een nieuwe klant te registreren
    public static class RegistratieCardBuilder
    {
        public static string Build(BotResponse response, Afbeeldingen img)
        {
            var body = new List<object>
            {
                Kolommen(
                    Kolom("auto", Afbeelding(img.Logo, "CardVault logo", pixelWidth: 40, pixelHeight: 40)),
                    Kolom("stretch", Tekst("Registreer als klant", size: "Large", weight: "Bolder"))),
                Tekst(response.Answer),
                Invoer("voornaam", "Voornaam", "Bv. Arne"),
                Invoer("achternaam", "Achternaam", "Bv. Van Gorp"),
                Invoer("email", "E-mailadres", "naam@voorbeeld.be", style: "Email"),
                Invoer("telefoon", "Telefoon", "Bv. 0470 12 34 56", style: "Tel")
            };

            var acties = new List<object>
            {
                Knop("Registreer", new { actie = "registreer" }, style: "positive")
            };

            return Bouw(body, acties);
        }

        private static object Invoer(string id, string label, string placeholder, string? style = null) => new
        {
            type = "Input.Text",
            id,
            label,
            placeholder,
            style,
            isRequired = true,
            errorMessage = $"{label} is verplicht."
        };
    }
}
