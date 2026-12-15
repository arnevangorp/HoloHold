using System.ComponentModel.DataAnnotations;

namespace HoloHold.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        // Unique: used by the bot to recognise an existing customer
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 1 customer -> many reservations
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
