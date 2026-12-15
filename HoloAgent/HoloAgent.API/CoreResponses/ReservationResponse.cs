using HoloHold.Core.Models;
using System.Text.Json.Serialization;

namespace HoloAgent.API.CoreResponses
{
    // One reservation: the agent answers with a "reservation"
    public class ReservationResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("reservation")]
        public ReservationModel? Reservation { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
