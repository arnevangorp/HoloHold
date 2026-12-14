using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoloHold.Domain.Entities
{
    public class Card
    {
        public int Id { get; set; }

        // Base image URL from TCGdex, e.g. "https://assets.tcgdex.net/en/sv/sv03/125".
        // Add "/low.png" for small images (search results) or "/high.png" for large ones (detail card).
        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string SetName { get; set; } = string.Empty;

        // Number printed on the card, e.g. "125/197"
        [Required]
        public string CardNumber { get; set; } = string.Empty;

        // e.g. "Rare Holo", "Ultra Rare", "Special Illustration Rare"
        [Required]
        public string Rarity { get; set; } = string.Empty;

        public CardCondition Condition { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        // 1 card -> many reservation lines
        public ICollection<CardReservation> CardReservations { get; set; } = new List<CardReservation>();
    }
}
