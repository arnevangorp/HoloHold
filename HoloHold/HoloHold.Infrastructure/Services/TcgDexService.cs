using System.Net.Http.Json;

namespace HoloHold.Infrastructure.Services
{
    public class TcgDexService : ITcgDexService
    {
        private readonly HttpClient _httpClient;

        // HttpClient with BaseAddress is configured in Program.cs (AddHttpClient)
        public TcgDexService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> GetCardImageUrlAsync(string externalCardId, string quality = "high")
        {
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync($"cards/{Uri.EscapeDataString(externalCardId)}");
            }
            catch (HttpRequestException)
            {
                // TCGdex unreachable: show the card without image instead of failing
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var card = await response.Content.ReadFromJsonAsync<TcgDexCardResponse>();
            if (string.IsNullOrEmpty(card?.Image))
            {
                return null;
            }

            // TCGdex gives a base URL, e.g. https://assets.tcgdex.net/en/sv/sv03/125
            // png instead of webp because Teams shows png reliably
            return $"{card.Image}/{quality}.png";
        }

        // Only the field we need from the TCGdex card response
        private class TcgDexCardResponse
        {
            public string? Image { get; set; }
        }
    }
}
