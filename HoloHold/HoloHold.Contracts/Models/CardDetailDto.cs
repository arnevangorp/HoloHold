namespace HoloHold.Contracts.Models
{
    // All info of one card (card detail card)
    public class CardDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SetName { get; set; }
        public string CardNumber { get; set; }
        public string Rarity { get; set; }
        public string Condition { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; }
    }
}
