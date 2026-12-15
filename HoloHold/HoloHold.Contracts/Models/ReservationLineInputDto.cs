using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HoloHold.Contracts.Models
{
    // One card in a new or changed reservation.
    // Quantity 0 is only used when updating, to remove a card.
    public class ReservationLineInputDto
    {
        [Required]
        public int CardId { get; set; }

        [Range(0, 100)]
        [DefaultValue(1)]
        public int Quantity { get; set; } = 1;
    }
}
