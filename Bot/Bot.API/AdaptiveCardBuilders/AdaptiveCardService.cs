using Bot.API.CoreResponses;

namespace Bot.API.AdaptiveCardBuilders
{
    // Kiest op basis van het "type" in het antwoord van de agent welke card gebouwd wordt.
    public class AdaptiveCardService
    {
        private readonly Afbeeldingen _afbeeldingen;

        public AdaptiveCardService(IConfiguration config)
        {
            _afbeeldingen = config.GetSection("Afbeeldingen").Get<Afbeeldingen>() ?? new Afbeeldingen();
        }

        // Geeft null terug als het type onbekend is; dan sturen we gewone tekst.
        public string? Build(BotResponse response) => response.Type switch
        {
            "welkom" => WelkomCardBuilder.Build(response, _afbeeldingen),
            "kaarten" => KaartenCardBuilder.Build(response, _afbeeldingen),
            "kaartDetail" => KaartDetailCardBuilder.Build(response, _afbeeldingen),
            "registratie" => RegistratieCardBuilder.Build(response, _afbeeldingen),
            "reservatieFormulier" => ReservatieFormulierCardBuilder.Build(response, _afbeeldingen),
            "reservatieBevestiging" => ReservatieBevestigingCardBuilder.Build(response, _afbeeldingen),
            "reservaties" => ReservatiesCardBuilder.Build(response, _afbeeldingen),
            _ => null
        };
    }
}
