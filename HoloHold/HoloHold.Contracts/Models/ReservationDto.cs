namespace HoloHold.Contracts.Models
{
    // Used for the confirmation card and for "my reservations"
    public class ReservationDto
    {
        public int Id { get; set; }

        // null for a guest
        public int? CustomerId { get; set; }

        // Customer's full name, or the GuestName for a guest
        public string Name { get; set; }

        public DateTime PickupDate { get; set; }
        public string PickupCode { get; set; }
        public string? Remark { get; set; }
        public decimal DiscountPercentage { get; set; }

        // Sum of the lines minus the discount
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }
        public List<ReservationLineDto> Lines { get; set; } = new();
    }
}
