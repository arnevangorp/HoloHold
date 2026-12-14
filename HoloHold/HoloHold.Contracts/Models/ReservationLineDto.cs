namespace HoloHold.Contracts.Models
{
    public class ReservationLineDto
    {
        public int CardId { get; set; }

        // Flattened from Card by AutoMapper (Card.Name -> CardName, ...)
        public string CardName { get; set; }
        public string CardImageUrl { get; set; }
        public string CardCondition { get; set; }

        public int Quantity { get; set; }
        public decimal PriceAtReservation { get; set; }
    }
}
