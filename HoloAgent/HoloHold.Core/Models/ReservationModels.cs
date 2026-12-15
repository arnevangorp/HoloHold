using System.ComponentModel;

namespace HoloHold.Core.Models
{
    // Same fields as ReservationDto (GET/POST/PUT api/reservations)
    public class ReservationModel
    {
        public int Id { get; set; }

        // null for a guest
        public int? CustomerId { get; set; }

        // Customer's full name, or the guest name
        public string Name { get; set; }
        public DateOnly PickupDate { get; set; }

        // e.g. "HH-4K7P": the customer shows this in the shop
        public string PickupCode { get; set; }
        public string? Remark { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ReservationLineModel> Lines { get; set; } = new();
    }

    // Same fields as ReservationLineDto
    public class ReservationLineModel
    {
        public int CardId { get; set; }
        public string CardName { get; set; }
        public string? CardImageUrl { get; set; }
        public string CardCondition { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtReservation { get; set; }
    }

    // Same fields as ReservationLineInputDto. Also used as tool parameter, so it has descriptions.
    public class ReservationLineInputModel
    {
        [Description("Id of the card")]
        public int CardId { get; set; }

        [Description("Number of copies. When updating: 0 removes the card from the reservation.")]
        public int Quantity { get; set; } = 1;
    }

    // Same fields as CreateReservationDto (POST api/reservations)
    public class CreateReservationModel
    {
        public int? CustomerId { get; set; }
        public string? GuestName { get; set; }
        public DateOnly PickupDate { get; set; }
        public string? Remark { get; set; }
        public List<ReservationLineInputModel> Lines { get; set; } = new();
    }

    // Same fields as UpdateReservationDto (PUT api/reservations/{pickupCode})
    public class UpdateReservationModel
    {
        public DateOnly? PickupDate { get; set; }
        public string? Remark { get; set; }
        public List<ReservationLineInputModel>? Lines { get; set; }
    }
}
