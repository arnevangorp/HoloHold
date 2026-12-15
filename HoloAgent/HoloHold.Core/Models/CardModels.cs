namespace HoloHold.Core.Models
{
    // Same fields as CardDetailDto in HoloHold.Contracts (GET api/cards/{id})
    public class CardDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SetName { get; set; }
        public string CardNumber { get; set; }
        public string Rarity { get; set; }

        // e.g. "NearMint"
        public string Condition { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl { get; set; }
    }

    // Same fields as SetDto (GET api/cards/sets)
    public class SetModel
    {
        public string SetName { get; set; }
        public int CardCount { get; set; }
    }
}
