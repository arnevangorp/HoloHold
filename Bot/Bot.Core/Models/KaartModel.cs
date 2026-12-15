namespace Bot.Core.Models
{
    public class KaartModel
    {
        public int Id { get; set; }
        public string ExternKaartId { get; set; }
        public string Naam { get; set; }
        public string SetNaam { get; set; }
        public string Zeldzaamheid { get; set; }
        public string Conditie { get; set; }
        public decimal Prijs { get; set; }
        public int Voorraad { get; set; }
        public bool IsTeKoop { get; set; }

        // Wordt door de CardVault-API ingevuld via de TCGdex-API
        public string? AfbeeldingUrl { get; set; }
    }
}
