namespace HoloHold.Contracts.Models
{
    // Which sets the shop has in stock (GetSets tool)
    public class SetDto
    {
        public string SetName { get; set; }
        public int CardCount { get; set; }
    }
}
