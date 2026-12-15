using HoloHold.Core.Models;
using System.Text.Json.Serialization;

namespace HoloAgent.API.CoreResponses
{
    // Form to reserve a card: the agent answers with a "reservationForm"
    public class ReservationFormResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("reservationForm")]
        public ReservationForm? ReservationForm { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }

    public class ReservationForm
    {
        [JsonPropertyName("customerId")]
        public int? CustomerId { get; set; }

        [JsonPropertyName("guestName")]
        public string? GuestName { get; set; }

        [JsonPropertyName("card")]
        public CardDetailModel? Card { get; set; }
    }
}
