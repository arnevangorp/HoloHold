using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoloHold.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; set; }

        // Optional: null when the reservation is made as a guest
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        // Contact details are always stored here (copied from Customer when known)
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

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
