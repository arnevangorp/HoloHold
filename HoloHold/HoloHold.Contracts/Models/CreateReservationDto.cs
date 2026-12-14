using System.ComponentModel.DataAnnotations;

namespace HoloHold.Contracts.Models
{
    // Customer: fill CustomerId (the discount is applied for more than 1 card).
    // Guest: leave CustomerId empty and fill GuestName.
    public class CreateReservationDto
    {
        public int? CustomerId { get; set; }

        public string? GuestName { get; set; }

        [Required]
        public DateTime PickupDate { get; set; }

        public string? Remark { get; set; }

        [Required]
        [MinLength(1)]
        public List<ReservationLineInputDto> Lines { get; set; } = new();
    }
}
