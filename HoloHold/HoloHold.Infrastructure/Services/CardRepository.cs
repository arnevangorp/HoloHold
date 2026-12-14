using HoloHold.Domain.Entities;
using HoloHold.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace HoloHold.Infrastructure.Services
{
    public class CardRepository : ICardRepository
    {
        private readonly CardDbContext _context;

        public CardRepository(CardDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Card>> GetCardsAsync()
        {
            return await _context.Cards
                .OrderBy(c => c.Name)
                .ThenBy(c => c.SetName)
                .ToListAsync();
        }

        public async Task<Card?> GetCardAsync(int cardId)
        {
            return await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId);
        }

        public async Task<IEnumerable<Card>> GetCardsByIdsAsync(IEnumerable<int> cardIds)
        {
            return await _context.Cards.Where(c => cardIds.Contains(c.Id)).ToListAsync();
        }

        // Set name -> number of cards in stock in that set
        public async Task<Dictionary<string, int>> GetCardCountPerSetAsync()
        {
            return await _context.Cards
                .Where(c => c.Stock > 0)
                .GroupBy(c => c.SetName)
                .Select(g => new { SetName = g.Key, CardCount = g.Sum(c => c.Stock) })
                .OrderBy(s => s.SetName)
                .ToDictionaryAsync(s => s.SetName, s => s.CardCount);
        }

        // Cards in stock that match the filters, best match first:
        // exact name > name starts with the search > name contains the search,
        // then the best condition and the lowest price.
        public async Task<IEnumerable<Card>> SearchCardsAsync(string? name, string? setName, CardCondition? condition, int maxResults)
        {
            var query = _context.Cards.Where(c => c.Stock > 0);

            if (!string.IsNullOrWhiteSpace(name))
            {
                name = name.Trim();
                query = query.Where(c => c.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(setName))
            {
                setName = setName.Trim();
                query = query.Where(c => c.SetName.Contains(setName));
            }

            if (condition != null)
            {
                query = query.Where(c => c.Condition == condition.Value);
            }

            var cards = await query.ToListAsync();

            return cards
                .OrderByDescending(c => NameScore(c.Name, name))
                .ThenBy(c => c.Condition)   // Mint first, Poor last (enum order)
                .ThenBy(c => c.Price)
                .Take(maxResults)
                .ToList();
        }

        private static int NameScore(string cardName, string? search)
        {
            if (string.IsNullOrWhiteSpace(search)) return 0;
            if (cardName.Equals(search, StringComparison.OrdinalIgnoreCase)) return 2;
            if (cardName.StartsWith(search, StringComparison.OrdinalIgnoreCase)) return 1;
            return 0;
        }
    }
}
