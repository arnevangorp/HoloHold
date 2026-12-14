namespace HoloHold.Contracts.Models
{
    // Used for the confirmation card and for "my reservations"
    public class ReservationDto
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime PickupDate { get; set; }
        public string PickupCode { get; set; }
        public string? Remark { get; set; }
        public decimal DiscountPercentage { get; set; }

        // Sum of the lines minus the discount, calculated in the service or mapping
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }
        public List<ReservationLineDto> Lines { get; set; } = new();
    }
}
