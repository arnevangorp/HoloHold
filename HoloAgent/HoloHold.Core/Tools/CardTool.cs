using HoloHold.Core.Models;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;

namespace HoloHold.Core.Tools
{
    public class CardTool : HoloHoldApiTool
    {
        public CardTool(IConfiguration config) : base(config)
        {
        }

        // GET api/cards/search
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

            if (query.Count == 0) return new List<CardSearchResultModel>();

            var (cards, _) = await SendAsync<List<CardSearchResultModel>>(() => HttpClient.GetAsync($"cards/search?{string.Join("&", query)}"));
            return cards ?? new List<CardSearchResultModel>();
        }

        // GET api/cards/{id}
        [Description("Gets all details of one card: set, card number, rarity, condition, price, stock and a large image. " +
                     "Returns null when the card doesn't exist. Give the result in JSON syntax.")]
        public async Task<CardDetailModel?> GetCardDetailsAsync(
            [Description("Id of the card")] int cardId)
        {
            var (card, _) = await SendAsync<CardDetailModel>(() => HttpClient.GetAsync($"cards/{cardId}"));
            return card;
        }

        // GET api/cards/sets
        [Description("Gets the sets the shop has cards in stock of, with the number of cards per set.")]
        public async Task<List<SetModel>> GetSetsAsync()
        {
            var (sets, _) = await SendAsync<List<SetModel>>(() => HttpClient.GetAsync("cards/sets"));
            return sets ?? new List<SetModel>();
        }
    }
}
