namespace HoloAgent.API.Models
{
    public class ChatResponseDto
    {
        // "text": Reply is normal text, "card": Reply is Adaptive Card JSON
        public string Type { get; set; } = "text";
        public string Reply { get; set; } = string.Empty;
    }
}
