namespace HoloHold.Infrastructure.Services
{
    public interface ITcgDexService
    {
        // Returns the image URL of a card, or null when the card is not found.
        // quality: "high" (600x825, detail card) or "low" (245x337, search results)
        Task<string?> GetCardImageUrlAsync(string externalCardId, string quality = "high");
    }
}
