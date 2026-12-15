using HoloHold.Domain.Entities;

namespace HoloHold.Infrastructure.Services
{
    public interface ICardRepository
    {
        Task<IEnumerable<Card>> GetCardsAsync();
        Task<Card?> GetCardAsync(int cardId);
        Task<IEnumerable<Card>> GetCardsByIdsAsync(IEnumerable<int> cardIds);
        Task<Dictionary<string, int>> GetCardCountPerSetAsync();
        Task<IEnumerable<Card>> SearchCardsAsync(string? name, string? setName, CardCondition? condition, int maxResults);
    }
}
