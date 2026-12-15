namespace Bot.Core.Models
{
    // Wat een tool aan de agent teruggeeft: zo weet de agent ook WAAROM iets mislukte
    // (bv. "niet genoeg voorraad") in plaats van alleen null te krijgen.
    public class ToolResultaat<T>
    {
        public bool Gelukt { get; set; }
        public string? Foutmelding { get; set; }
        public T? Data { get; set; }

        public static ToolResultaat<T> Ok(T? data) => new() { Gelukt = true, Data = data };
        public static ToolResultaat<T> Fout(string melding) => new() { Gelukt = false, Foutmelding = melding };
    }
}
