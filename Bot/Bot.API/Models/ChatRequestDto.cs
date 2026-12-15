using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Bot.API.Models
{
    public class ChatRequestDto
    {
        [Required(ErrorMessage = "SessionId is required.")]
        public string SessionId { get; set; }

        // Wat de klant typte. Mag leeg zijn als Data gevuld is.
        public string? Message { get; set; }

        // De data van een ingediend adaptive card-formulier (Action.Submit),
        // bv. { "actie": "reserveer", "kaartId": 3, "aantal": "1", ... }
        public JsonElement? Data { get; set; }
    }
}
