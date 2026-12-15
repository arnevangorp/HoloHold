namespace Bot.API.Models
{
    public class ChatResponseDto
    {
        // "text" = Reply is gewone tekst, "card" = Reply is adaptive card-JSON
        public string Type { get; set; } = "text";
        public string Reply { get; set; }
    }
}
