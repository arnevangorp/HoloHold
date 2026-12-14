using HoloHold.Domain.Entities;

namespace HoloHold.Infrastructure.Services
{
    public interface IReservationRepository
    {
        Task<Reservation?> GetReservationAsync(int reservationId);
        Task<Reservation?> GetReservationByPickupCodeAsync(string pickupCode);
        Task<IEnumerable<Reservation>> GetReservationsForCustomerAsync(int customerId);
        Task<bool> PickupCodeExistsAsync(string pickupCode);
        void AddReservation(Reservation reservation);
        void DeleteReservation(Reservation reservation);
        Task<bool> SaveChangesAsync();
    }
}
