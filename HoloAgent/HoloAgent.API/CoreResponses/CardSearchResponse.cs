using HoloHold.Core.Models;
using System.Text.Json.Serialization;

namespace HoloAgent.API.CoreResponses
{
    public class CardSearchResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("cards")]
        public List<CardSearchResultModel> Cards { get; set; } = new();

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
