using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using HoloHold.Domain.Entities;
using HoloHold.Contracts.Models;
using HoloHold.Infrastructure.Services;

namespace HoloHold.API.Controllers
{
    [Route("api/reservations")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private const decimal CustomerDiscountPercentage = 5;

        private readonly IReservationRepository _reservationRepository;
        private readonly ICardRepository _cardRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ITcgDexService _tcgDexService;
        private readonly IMapper _mapper;

        public ReservationsController(IReservationRepository reservationRepository, ICardRepository cardRepository,
            ICustomerRepository customerRepository, ITcgDexService tcgDexService, IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _cardRepository = cardRepository;
            _customerRepository = customerRepository;
            _tcgDexService = tcgDexService;
            _mapper = mapper;
        }

        [HttpGet("{pickupCode}")]
        public async Task<ActionResult<ReservationDto>> GetReservation(string pickupCode)
        {
            var reservation = await _reservationRepository.GetReservationByPickupCodeAsync(pickupCode);

            if (reservation == null)
            {
                return NotFound();
            }

            return Ok(await MapWithImagesAsync(reservation));
        }

        [HttpPost]
        public async Task<ActionResult<ReservationDto>> CreateReservation(CreateReservationDto reservation)
        {
            // Customer or guest
            Customer? customer = null;

            // CustomerId 0 (Swagger's default) or empty means: guest
            if (reservation.CustomerId > 0)
            {
                customer = await _customerRepository.GetCustomerAsync(reservation.CustomerId.Value);

                if (customer == null)
                {
                    return NotFound("Customer not found.");
                }
            }
            else if (string.IsNullOrWhiteSpace(reservation.GuestName))
            {
                return BadRequest("Give a CustomerId or a GuestName.");
            }

            if (reservation.PickupDate < DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("The pickup date can't be in the past.");
            }

            if (reservation.Lines.Any(l => l.Quantity < 1))
            {
                return BadRequest("Every card needs a quantity of at least 1.");
            }

            // The same card twice in the request counts as one line
            var requestedLines = reservation.Lines
                .GroupBy(l => l.CardId)
                .Select(g => new { CardId = g.Key, Quantity = g.Sum(l => l.Quantity) })
                .ToList();

            var cards = (await _cardRepository.GetCardsByIdsAsync(requestedLines.Select(l => l.CardId).ToList())).ToList();

            // Check every card before changing anything
            foreach (var line in requestedLines)
            {
                var card = cards.FirstOrDefault(c => c.Id == line.CardId);

                if (card == null)
                {
                    return NotFound($"Card {line.CardId} not found.");
                }

                if (card.Stock < line.Quantity)
                {
                    return BadRequest($"Not enough stock for {card.Name} ({card.SetName}): {card.Stock} left.");
                }
            }

            var reservationEntity = new Reservation
            {
                CustomerId = customer?.Id,
                GuestName = customer == null ? reservation.GuestName!.Trim() : null,
                PickupDate = reservation.PickupDate,
                PickupCode = await GeneratePickupCodeAsync(),
                Remark = reservation.Remark
            };

            foreach (var line in requestedLines)
            {
                var card = cards.First(c => c.Id == line.CardId);

                // The price is copied, so a later price change doesn't change this reservation
                reservationEntity.CardReservations.Add(new CardReservation
                {
                    CardId = card.Id,
                    Quantity = line.Quantity,
                    PriceAtReservation = card.Price
                });

                card.Stock -= line.Quantity;
            }

            // Guests pay full price, customers get 5% when they reserve more than 1 card
            var totalQuantity = requestedLines.Sum(l => l.Quantity);
            reservationEntity.DiscountPercentage = customer != null && totalQuantity > 1 ? CustomerDiscountPercentage : 0;

            _reservationRepository.AddReservation(reservationEntity);
            await _reservationRepository.SaveChangesAsync();

            var createdReservation = await _reservationRepository.GetReservationAsync(reservationEntity.Id);
            var createdReservationToReturn = await MapWithImagesAsync(createdReservation!);

            return CreatedAtAction(nameof(GetReservation),
                new
                {
                    pickupCode = createdReservationToReturn.PickupCode
                },
                createdReservationToReturn);
        }

        [HttpPut("{pickupCode}")]
        public async Task<ActionResult<ReservationDto>> UpdateReservation(string pickupCode, UpdateReservationDto reservation)
        {
            var reservationEntity = await _reservationRepository.GetReservationByPickupCodeAsync(pickupCode);

            if (reservationEntity == null)
            {
                return NotFound();
            }

            if (reservation.PickupDate != null)
            {
                if (reservation.PickupDate.Value < DateOnly.FromDateTime(DateTime.Today))
                {
                    return BadRequest("The pickup date can't be in the past.");
                }

                reservationEntity.PickupDate = reservation.PickupDate.Value;
            }

            if (reservation.Remark != null)
            {
                reservationEntity.Remark = reservation.Remark;
            }

            if (reservation.Lines != null && reservation.Lines.Count > 0)
            {
                // The same card twice in the request counts as one change (last quantity wins)
                var changes = reservation.Lines
                    .GroupBy(l => l.CardId)
                    .Select(g => new { CardId = g.Key, Quantity = g.Last().Quantity })
                    .ToList();

                var cards = (await _cardRepository.GetCardsByIdsAsync(changes.Select(c => c.CardId).ToList())).ToList();

                // Check everything before changing anything
                foreach (var change in changes)
                {
                    var card = cards.FirstOrDefault(c => c.Id == change.CardId);

                    if (card == null)
                    {
                        return NotFound($"Card {change.CardId} not found.");
                    }

                    var existingLine = reservationEntity.CardReservations.FirstOrDefault(cr => cr.CardId == change.CardId);
                    var extraNeeded = change.Quantity - (existingLine?.Quantity ?? 0);

                    if (extraNeeded > card.Stock)
                    {
                        return BadRequest($"Not enough stock for {card.Name} ({card.SetName}): {card.Stock} left.");
                    }
                }

                foreach (var change in changes)
                {
                    var card = cards.First(c => c.Id == change.CardId);
                    var existingLine = reservationEntity.CardReservations.FirstOrDefault(cr => cr.CardId == change.CardId);

                    if (existingLine == null)
                    {
                        if (change.Quantity == 0)
                        {
                            continue;
                        }

                        // New card: added at the current price
                        reservationEntity.CardReservations.Add(new CardReservation
                        {
                            CardId = card.Id,
                            Quantity = change.Quantity,
                            PriceAtReservation = card.Price
                        });

                        card.Stock -= change.Quantity;
                    }
                    else if (change.Quantity == 0)
                    {
                        // Removed: the cards go back in stock
                        card.Stock += existingLine.Quantity;
                        reservationEntity.CardReservations.Remove(existingLine);
                    }
                    else
                    {
                        // Other quantity: only the difference changes the stock, the price stays the same
                        card.Stock -= change.Quantity - existingLine.Quantity;
                        existingLine.Quantity = change.Quantity;
                    }
                }

                if (reservationEntity.CardReservations.Count == 0)
                {
                    return BadRequest("A reservation needs at least one card. Delete the reservation to cancel it.");
                }

                var totalQuantity = reservationEntity.CardReservations.Sum(cr => cr.Quantity);
                reservationEntity.DiscountPercentage = reservationEntity.CustomerId != null && totalQuantity > 1 ? CustomerDiscountPercentage : 0;
            }

            await _reservationRepository.SaveChangesAsync();

            var updatedReservation = await _reservationRepository.GetReservationAsync(reservationEntity.Id);
            return Ok(await MapWithImagesAsync(updatedReservation!));
        }

        [HttpDelete("{pickupCode}")]
        public async Task<ActionResult> DeleteReservation(string pickupCode)
        {
            var reservationEntity = await _reservationRepository.GetReservationByPickupCodeAsync(pickupCode);

            if (reservationEntity == null)
            {
                return NotFound();
            }

            // Put the reserved cards back in stock
            foreach (var line in reservationEntity.CardReservations)
            {
                line.Card.Stock += line.Quantity;
            }

            _reservationRepository.DeleteReservation(reservationEntity);
            await _reservationRepository.SaveChangesAsync();

            return NoContent();
        }

        private async Task<ReservationDto> MapWithImagesAsync(Reservation reservation)
        {
            var reservationToReturn = _mapper.Map<ReservationDto>(reservation);
            var lines = reservation.CardReservations.ToList();

            var images = await Task.WhenAll(lines.Select(l => _tcgDexService.GetCardImageUrlAsync(l.Card.ExternalCardId, "low")));

            for (int i = 0; i < reservationToReturn.Lines.Count; i++)
            {
                reservationToReturn.Lines[i].CardImageUrl = images[i];
            }

            return reservationToReturn;
        }

        // e.g. "HH-4K7P": no 0/O and 1/I/L, so it's easy to read out loud in the shop
        private async Task<string> GeneratePickupCodeAsync()
        {
            const string characters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
            string pickupCode;

            do
            {
                var code = new string(Enumerable.Range(0, 4)
                    .Select(_ => characters[Random.Shared.Next(characters.Length)])
                    .ToArray());
                pickupCode = $"HH-{code}";
            }
            while (await _reservationRepository.PickupCodeExistsAsync(pickupCode));

            return pickupCode;
        }
    }
}
