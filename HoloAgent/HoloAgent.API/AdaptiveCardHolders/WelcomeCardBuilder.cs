using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 1: welcome with banner, logo and quick buttons
    public static class WelcomeCardBuilder
    {
        public static string Build(WelcomeResponse response, Images images)
        {
            var body = new List<object?>
            {
                Image(images.Banner, "HoloHold banner"),
                Header("Welkom bij HoloHold", "Gotta reserve 'em all!", images.Logo),
                Text(response.Answer, spacing: "Medium"),
                Text("Zoek kaarten op naam, set of conditie, bekijk prijs en voorraad en reserveer om af te halen in de winkel.",
                    subtle: true, size: "Small"),
                Text(response.Question, weight: "Bolder", spacing: "Medium")
            };

            var actions = new List<object>
            {
                Button("Zoek een kaart", new { message = "Ik wil een kaart zoeken", action = "search" }, style: "positive"),
                Button("Mijn reservaties", new { message = "Toon mijn reservaties", action = "myReservations" }),
                Button("Sets in voorraad", new { message = "Welke sets hebben jullie in voorraad?", action = "sets" })
            };

            return CardHelper.Build(body, actions);
        }
    }
}
