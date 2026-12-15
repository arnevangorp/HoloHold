using HoloHold.Core.Models;
using System.Text.Json.Serialization;

namespace HoloAgent.API.CoreResponses
{
    // All reservations of a customer: the agent answers with a "reservations" list
    public class ReservationsResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("reservations")]
        public List<ReservationModel> Reservations { get; set; } = new();

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
