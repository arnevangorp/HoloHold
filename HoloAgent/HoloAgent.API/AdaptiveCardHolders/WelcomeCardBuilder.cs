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
                Columns(
                    Column("auto", Image(images.Logo, "HoloHold logo", width: "48px", height: "48px")),
                    Column("stretch",
                        Text("Welkom bij HoloHold", size: "Large", weight: "Bolder"),
                        Text("Gotta reserve 'em all!", subtle: true, spacing: "None"))),
                Text(response.Answer, spacing: "Medium"),
                Text(response.Question, subtle: true)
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
