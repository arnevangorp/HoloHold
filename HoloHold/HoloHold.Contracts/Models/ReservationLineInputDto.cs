using System.ComponentModel.DataAnnotations;

namespace HoloHold.Contracts.Models
{
    // One card in a new or changed reservation
    public class ReservationLineInputDto
    {
        [Required]
        public int CardId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
