namespace HoloHold.Contracts.Models
{
    // One result in the search list (search results card)
    public class CardSearchResultDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SetName { get; set; }
        public string Condition { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public string Rarity { get; set; }
    }
}
