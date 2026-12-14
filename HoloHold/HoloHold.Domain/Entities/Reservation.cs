using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoloHold.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; set; }

        // Customer: CustomerId is filled (name, email, ... come from the account).
        // Guest: CustomerId is null and only GuestName is stored.
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public string? GuestName { get; set; }

        public DateTime PickupDate { get; set; }

        // Generated code the customer shows in the shop, e.g. "HH-4K7P"
        [Required]
        public string PickupCode { get; set; } = string.Empty;

        public string? Remark { get; set; }

        // 5 for customers reserving more than 1 card, otherwise 0. Stored so later rule changes don't affect it
        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercentage { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 1 reservation -> many reservation lines
        public ICollection<CardReservation> CardReservations { get; set; } = new List<CardReservation>();
    }
}
