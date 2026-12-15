using HoloHold.Core.Models;
using System.Text.Json.Serialization;

namespace HoloAgent.API.CoreResponses
{
    // Sets in stock: the agent answers with a "sets" list
    public class SetsResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("sets")]
        public List<SetModel> Sets { get; set; } = new();

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
