using HoloHold.Domain.Entities;
using HoloHold.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace HoloHold.Infrastructure.Services
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly CardDbContext _context;

        public ReservationRepository(CardDbContext context)
        {
            _context = context;
        }

        public async Task<Reservation?> GetReservationAsync(int reservationId)
        {
            return await _context.Reservations
                .Include(r => r.Customer)
                .Include(r => r.CardReservations)
                    .ThenInclude(cr => cr.Card)
                .FirstOrDefaultAsync(r => r.Id == reservationId);
        }

        // Not case sensitive: "hh-4k7p" finds "HH-4K7P"
        public async Task<Reservation?> GetReservationByPickupCodeAsync(string pickupCode)
        {
            var code = pickupCode.Trim().ToUpper();

            return await _context.Reservations
                .Include(r => r.Customer)
                .Include(r => r.CardReservations)
                    .ThenInclude(cr => cr.Card)
                .FirstOrDefaultAsync(r => r.PickupCode == code);
        }

        public async Task<IEnumerable<Reservation>> GetReservationsForCustomerAsync(int customerId)
        {
            return await _context.Reservations
                .Include(r => r.Customer)
                .Include(r => r.CardReservations)
                    .ThenInclude(cr => cr.Card)
                .Where(r => r.CustomerId == customerId)
                .OrderBy(r => r.PickupDate)
                .ToListAsync();
        }

        public async Task<bool> PickupCodeExistsAsync(string pickupCode)
        {
            return await _context.Reservations.AnyAsync(r => r.PickupCode == pickupCode);
        }

        public void AddReservation(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
        }

        public void DeleteReservation(Reservation reservation)
        {
            _context.Reservations.Remove(reservation);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() >= 0);
        }
    }
}
