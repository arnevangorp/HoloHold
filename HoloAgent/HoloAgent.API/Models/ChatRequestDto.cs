using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace HoloAgent.API.Models
{
    public class ChatRequestDto
    {
        [Required(ErrorMessage = "SessionId is required.")]
        public string SessionId { get; set; } = string.Empty;

        // What the user typed. Can be empty when Data is filled.
        public string? Message { get; set; }

        // Data of a clicked button or submitted form in an Adaptive Card (Action.Submit),
        // e.g. { "action": "reserve", "cardId": 3, "quantity": "1", "pickupDate": "2026-12-19" }
        public JsonElement? Data { get; set; }
    }
}
