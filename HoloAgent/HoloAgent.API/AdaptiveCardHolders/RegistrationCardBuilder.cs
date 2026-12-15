using HoloAgent.API.CoreResponses;
using static HoloAgent.API.AdaptiveCardHolders.CardHelper;

namespace HoloAgent.API.AdaptiveCardHolders
{
    // Card 4: form to register as a new customer
    public static class RegistrationCardBuilder
    {
        public static string Build(RegistrationResponse response, Images images)
        {
            var body = new List<object?>
            {
                Columns(
                    Column("auto", Image(images.Logo, "HoloHold logo", width: "40px", height: "40px")),
                    Column("stretch", Text("Registreer als klant", size: "Large", weight: "Bolder"))),
                Text(response.Answer),
                Input("firstName", "Voornaam", "Bv. Arne", required: true),
                Input("lastName", "Achternaam", "Bv. Van Gorp", required: true),
                Input("email", "E-mailadres", "naam@voorbeeld.be", required: true, style: "Email"),
                Input("phoneNumber", "Telefoon (optioneel)", "Bv. 0470 12 34 56", required: false, style: "Tel"),
                Text("Klanten krijgen 5% korting als ze meer dan 1 kaart reserveren.", subtle: true, size: "Small")
            };

            var actions = new List<object>
            {
                Button("Registreer", new { message = "Ik registreer me als klant", action = "register" }, style: "positive")
            };

            return CardHelper.Build(body, actions);
        }

        private static object Input(string id, string label, string placeholder, bool required, string? style = null) => new
        {
            type = "Input.Text",
            id,
            label,
            placeholder,
            style,
            isRequired = required,
            errorMessage = required ? $"{label} is verplicht." : null
        };
    }
}
