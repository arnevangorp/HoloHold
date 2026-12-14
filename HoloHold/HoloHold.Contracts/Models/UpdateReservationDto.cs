using System.ComponentModel.DataAnnotations;

namespace HoloHold.Contracts.Models
{
    // Fields left empty (null) stay unchanged
    public class UpdateReservationDto
    {
        public DateTime? PickupDate { get; set; }

        public string? Remark { get; set; }

        // When filled, replaces the cards/quantities of the reservation
        public List<ReservationLineInputDto>? Lines { get; set; }
    }
}
