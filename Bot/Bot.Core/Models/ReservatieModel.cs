namespace Bot.Core.Models
{
    public class ReservatieModel
    {
        public int Id { get; set; }
        public int KlantId { get; set; }
        public DateTime Ophaaldatum { get; set; }

        // Open, Klaar, Afgehaald of Geannuleerd
        public string Status { get; set; }
        public string Ophaalcode { get; set; }
        public string? Opmerking { get; set; }
        public DateTime AangemaaktOp { get; set; }
        public List<ReservatieLijnModel> Lijnen { get; set; } = new();

        public decimal Totaal => Lijnen.Sum(l => l.PrijsBijReservatie * l.Aantal);
    }

    public class ReservatieLijnModel
    {
        public int Id { get; set; }
        public int KaartId { get; set; }
        public string KaartNaam { get; set; }
        public string? AfbeeldingUrl { get; set; }
        public int Aantal { get; set; }
        public decimal PrijsBijReservatie { get; set; }
    }

    public class NieuweReservatieModel
    {
        public int KlantId { get; set; }
        public int KaartId { get; set; }
        public int Aantal { get; set; }
        public DateTime Ophaaldatum { get; set; }
        public string? Opmerking { get; set; }
    }

    public class WijzigReservatieModel
    {
        public DateTime? Ophaaldatum { get; set; }
        public int? Aantal { get; set; }
        public string? Opmerking { get; set; }
    }

    public class StatusModel
    {
        public string Status { get; set; }
    }
}
