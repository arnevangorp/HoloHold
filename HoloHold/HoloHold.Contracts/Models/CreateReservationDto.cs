using System.ComponentModel.DataAnnotations;

namespace HoloHold.Contracts.Models
{
    // Used for both guests and customers.
    // Customer: fill CustomerId, contact details are taken from the account and the discount is applied.
    // Guest: leave CustomerId empty and fill FirstName, LastName and Email.
    public class CreateReservationDto
    {
        public int? CustomerId { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        [Required]
        public DateTime PickupDate { get; set; }

        public string? Remark { get; set; }

        [Required]
        [MinLength(1)]
        public List<ReservationLineInputDto> Lines { get; set; } = new();
    }
}
