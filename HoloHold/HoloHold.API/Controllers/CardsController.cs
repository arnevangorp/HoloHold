using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using HoloHold.Domain.Entities;
using HoloHold.Contracts.Models;
using HoloHold.Infrastructure.Services;

namespace HoloHold.API.Controllers
{
    [Route("api/cards")]
    [ApiController]
    public class CardsController : ControllerBase
    {
        private readonly ICardRepository _cardRepository;
        private readonly ITcgDexService _tcgDexService;
        private readonly IMapper _mapper;

        public CardsController(ICardRepository cardRepository, ITcgDexService tcgDexService, IMapper mapper)
        {
            _cardRepository = cardRepository;
            _tcgDexService = tcgDexService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CardDetailDto>>> GetCards()
        {
            var cards = await _cardRepository.GetCardsAsync();
            return Ok(_mapper.Map<IEnumerable<CardDetailDto>>(cards));
        }

        [HttpGet("sets")]
        public async Task<ActionResult<IEnumerable<SetDto>>> GetSets()
        {
            var sets = await _cardRepository.GetCardCountPerSetAsync();
            return Ok(_mapper.Map<IEnumerable<SetDto>>(sets));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CardDetailDto>> GetCard(int id)
        {
            var card = await _cardRepository.GetCardAsync(id);

            if (card == null)
            {
                return NotFound();
            }

            var cardToReturn = _mapper.Map<CardDetailDto>(card);
            cardToReturn.ImageUrl = await _tcgDexService.GetCardImageUrlAsync(card.ExternalCardId, "high");

            return Ok(cardToReturn);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CardSearchResultDto>>> SearchCards(string? name, string? set, string? condition)
        {
            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(set) && string.IsNullOrWhiteSpace(condition))
            {
                return BadRequest("Give at least a name, set or condition.");
            }

            CardCondition? cardCondition = null;

            if (!string.IsNullOrWhiteSpace(condition))
            {
                if (!Enum.TryParse(condition.Replace(" ", ""), true, out CardCondition parsedCondition))
                {
                    return BadRequest($"Unknown condition. Use one of: {string.Join(", ", Enum.GetNames<CardCondition>())}");
                }

                cardCondition = parsedCondition;
            }

            var cards = (await _cardRepository.SearchCardsAsync(name, set, cardCondition, 5)).ToList();
            var cardsToReturn = _mapper.Map<List<CardSearchResultDto>>(cards);

            var images = await Task.WhenAll(cards.Select(c => _tcgDexService.GetCardImageUrlAsync(c.ExternalCardId, "low")));

            for (int i = 0; i < cardsToReturn.Count; i++)
            {
                cardsToReturn[i].ImageUrl = images[i];
            }

            return Ok(cardsToReturn);
        }
    }
}
