using HoloHold.Core.Models;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Net.Http.Json;

namespace HoloHold.Core.Tools
{
    public class CardTool
    {
        private readonly HttpClient _httpClient;

        public CardTool()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(config["HoloHoldApi:Url"])
            };
        }

        [Description("Searches the Pokémon cards that are in stock in the shop, by name, set and/or condition. " +
                     "Returns at most 5 cards, best match first. Give the result in JSON syntax.")]
        public async Task<List<CardSearchResultModel>> SearchCardsAsync(
            [Description("(Part of) the card name in English, e.g. 'Charizard', 'Umbreon VMAX'. Leave empty to search on set or condition only.")] string? name = null,
            [Description("(Part of) the English set name, e.g. 'Evolving Skies', '151'. Leave empty when the user doesn't mention a set.")] string? set = null,
            [Description("Card condition: Mint, NearMint, Excellent, Good, LightPlayed, Played or Poor. Leave empty when the user doesn't mention a condition.")] string? condition = null)
        {
            var query = new List<string>();

            if (!string.IsNullOrWhiteSpace(name)) query.Add($"name={Uri.EscapeDataString(name)}");
            if (!string.IsNullOrWhiteSpace(set)) query.Add($"set={Uri.EscapeDataString(set)}");
            if (!string.IsNullOrWhiteSpace(condition)) query.Add($"condition={Uri.EscapeDataString(condition)}");

            var response = await _httpClient.GetAsync($"cards/search?{string.Join("&", query)}");
            if (!response.IsSuccessStatusCode) return new List<CardSearchResultModel>();

            var result = await response.Content.ReadFromJsonAsync<List<CardSearchResultModel>>();
            return result ?? new List<CardSearchResultModel>();
        }
    }
}
