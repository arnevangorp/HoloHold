using HoloAgent.API.CoreResponses;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Picks the right card builder for the "type" in the agent's answer.
    public class AdaptiveCardService
    {
        private readonly Images _images;

        public AdaptiveCardService(IConfiguration config)
        {
            _images = config.GetSection("Images").Get<Images>() ?? new Images();
        }

        // Returns null for an unknown type: then the controller sends normal text.
        public string? Build(BotResponse response) => response.Type switch
        {
            "welcome" => WelcomeCardBuilder.Build(response, _images),
            "cards" => CardSearchCardBuilder.Build(response, _images),
            "cardDetail" => CardDetailCardBuilder.Build(response, _images),
            "registration" => RegistrationCardBuilder.Build(response, _images),
            "reservationForm" => ReservationFormCardBuilder.Build(response, _images),
            "reservation" => ReservationCardBuilder.Build(response, _images),
            "reservations" => ReservationsCardBuilder.Build(response, _images),
            _ => null
        };
    }
}
