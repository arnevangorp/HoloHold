using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoloHold.Domain.Entities
{
    public class Card
    {
        public int Id { get; set; }

        // Id of the card in the TCGdex API, e.g. "sv03-125".
        // The image is fetched from TCGdex with this id (see ITcgDexService).
        [Required]
        public string ExternalCardId { get; set; } = string.Empty;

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
