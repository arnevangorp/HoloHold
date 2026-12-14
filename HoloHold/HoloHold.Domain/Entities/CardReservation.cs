using System.ComponentModel.DataAnnotations.Schema;

namespace HoloHold.Domain.Entities
{
    // One line of a reservation: which card, how many, and at what price
    public class CardReservation
    {
        public int Id { get; set; }

        // many lines -> 1 reservation
        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;

        // many lines -> 1 card
        public int CardId { get; set; }
        public Card Card { get; set; } = null!;

        public int Quantity { get; set; }

        // Copy of Card.Price at the moment of reserving, so later price changes don't affect it
        [Column(TypeName = "decimal(10,2)")]
        public decimal PriceAtReservation { get; set; }
    }
}
