namespace HoloHold.Contracts.Models
{
    // Only what you send is changed, everything else stays as it is.
    public class UpdateReservationDto
    {
        public DateOnly? PickupDate { get; set; }

        public string? Remark { get; set; }

        // Only the cards you want to change. Cards not in this list stay in the reservation.
        // - card not in the reservation yet -> added
        // - card already in the reservation -> quantity becomes the new quantity
        // - quantity 0                      -> card is removed
        public List<ReservationLineInputDto>? Lines { get; set; }
    }
}
