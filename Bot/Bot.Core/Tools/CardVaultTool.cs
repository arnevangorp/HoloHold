using Bot.Core.Models;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;

namespace Bot.Core.Tools
{
    // De 9 tool-functies uit het projectvoorstel. Elke functie roept één endpoint van de CardVault-API aan.
    public class CardVaultTool
    {
        private readonly HttpClient _httpClient;

        public CardVaultTool(IConfiguration config)
        {
            var url = config["CardVaultApi:Url"]
                ?? throw new InvalidOperationException("CardVaultApi:Url ontbreekt in appsettings.json.");

            _httpClient = new HttpClient { BaseAddress = new Uri(url) };
        }

        // ---------- Lezen ----------

        [Description("Searches the cards the shop has in stock. All filters are optional. Returns each card with id, name, set, rarity, condition, price, stock and image url.")]
        public async Task<ToolResultaat<List<KaartModel>>> ZoekKaartenAsync(
            [Description("(Part of) the card name, e.g. 'Charizard'")] string? naam = null,
            [Description("(Part of) the set name, e.g. 'Obsidian Flames'")] string? set = null,
            [Description("Condition: Mint, Near Mint, Excellent or Played")] string? conditie = null)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(naam)) query.Add($"naam={Uri.EscapeDataString(naam)}");
            if (!string.IsNullOrWhiteSpace(set)) query.Add($"set={Uri.EscapeDataString(set)}");
            if (!string.IsNullOrWhiteSpace(conditie)) query.Add($"conditie={Uri.EscapeDataString(conditie)}");

            var url = query.Count == 0 ? "kaarten" : $"kaarten?{string.Join("&", query)}";
            return await VoerUitAsync<List<KaartModel>>(() => _httpClient.GetAsync(url));
        }

        [Description("Gets all details of one card by its id, including price, stock and image url.")]
        public async Task<ToolResultaat<KaartModel>> GetKaartDetailsAsync(
            [Description("Id of the card")] int kaartId)
        {
            return await VoerUitAsync<KaartModel>(() => _httpClient.GetAsync($"kaarten/{kaartId}"));
        }

        [Description("Gets the list of sets the shop has cards of, with the number of cards per set.")]
        public async Task<ToolResultaat<List<SetModel>>> GetSetsAsync()
        {
            return await VoerUitAsync<List<SetModel>>(() => _httpClient.GetAsync("kaarten/sets"));
        }

        [Description("Looks up an existing customer by email address. Gelukt is false when the customer does not exist yet.")]
        public async Task<ToolResultaat<KlantModel>> GetKlantAsync(
            [Description("Email address of the customer")] string email)
        {
            return await VoerUitAsync<KlantModel>(() => _httpClient.GetAsync($"klanten?email={Uri.EscapeDataString(email)}"));
        }

        [Description("Gets all reservations of a customer, with their lines, status, pickup date and pickup code.")]
        public async Task<ToolResultaat<List<ReservatieModel>>> GetMijnReservatiesAsync(
            [Description("Id of the customer")] int klantId)
        {
            return await VoerUitAsync<List<ReservatieModel>>(() => _httpClient.GetAsync($"klanten/{klantId}/reservaties"));
        }

        // ---------- Toevoegen ----------

        [Description("Registers a new customer. Ask for all four fields before calling this.")]
        public async Task<ToolResultaat<KlantModel>> RegistreerKlantAsync(
            [Description("First name")] string voornaam,
            [Description("Last name")] string achternaam,
            [Description("Email address")] string email,
            [Description("Phone number")] string telefoon)
        {
            var klant = new NieuweKlantModel { Voornaam = voornaam, Achternaam = achternaam, Email = email, Telefoon = telefoon };
            return await VoerUitAsync<KlantModel>(() => _httpClient.PostAsJsonAsync("klanten", klant));
        }

        [Description("Reserves a card for a registered customer. The API stores the card's current price and lowers the stock. Returns the reservation with its pickup code.")]
        public async Task<ToolResultaat<ReservatieModel>> MaakReservatieAsync(
            [Description("Id of the customer")] int klantId,
            [Description("Id of the card")] int kaartId,
            [Description("Number of copies")] int aantal,
            [Description("Pickup date in format yyyy-MM-dd")] string ophaaldatum,
            [Description("Optional remark of the customer")] string? opmerking = null)
        {
            if (!TryParseDatum(ophaaldatum, out var datum))
                return ToolResultaat<ReservatieModel>.Fout("Ongeldige ophaaldatum, gebruik het formaat yyyy-MM-dd.");

            var reservatie = new NieuweReservatieModel
            {
                KlantId = klantId,
                KaartId = kaartId,
                Aantal = aantal,
                Ophaaldatum = datum,
                Opmerking = opmerking
            };
            return await VoerUitAsync<ReservatieModel>(() => _httpClient.PostAsJsonAsync("reservaties", reservatie));
        }

        // ---------- Wijzigen ----------

        [Description("Changes the pickup date, the number of copies and/or the remark of an existing reservation. Only pass the fields that change.")]
        public async Task<ToolResultaat<ReservatieModel>> WijzigReservatieAsync(
            [Description("Id of the reservation")] int reservatieId,
            [Description("New pickup date in format yyyy-MM-dd")] string? ophaaldatum = null,
            [Description("New number of copies")] int? aantal = null,
            [Description("New remark")] string? opmerking = null)
        {
            DateTime? datum = null;
            if (!string.IsNullOrWhiteSpace(ophaaldatum))
            {
                if (!TryParseDatum(ophaaldatum, out var d))
                    return ToolResultaat<ReservatieModel>.Fout("Ongeldige ophaaldatum, gebruik het formaat yyyy-MM-dd.");
                datum = d;
            }

            var wijziging = new WijzigReservatieModel { Ophaaldatum = datum, Aantal = aantal, Opmerking = opmerking };
            return await VoerUitAsync<ReservatieModel>(() => _httpClient.PutAsJsonAsync($"reservaties/{reservatieId}", wijziging));
        }

        [Description("Cancels a reservation: sets its status to Geannuleerd and the API puts the stock back.")]
        public async Task<ToolResultaat<ReservatieModel>> AnnuleerReservatieAsync(
            [Description("Id of the reservation")] int reservatieId)
        {
            var status = new StatusModel { Status = "Geannuleerd" };
            return await VoerUitAsync<ReservatieModel>(() => _httpClient.PatchAsJsonAsync($"reservaties/{reservatieId}/status", status));
        }

        // ---------- Hulpfuncties ----------

        private static bool TryParseDatum(string tekst, out DateTime datum) =>
            DateTime.TryParseExact(tekst, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out datum);

        private static async Task<ToolResultaat<T>> VoerUitAsync<T>(Func<Task<HttpResponseMessage>> aanroep)
        {
            try
            {
                using var response = await aanroep();

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return ToolResultaat<T>.Fout("Niet gevonden.");

                if (!response.IsSuccessStatusCode)
                {
                    var fout = await response.Content.ReadAsStringAsync();
                    return ToolResultaat<T>.Fout($"De API gaf fout {(int)response.StatusCode}: {fout}");
                }

                // 204 No Content (bv. na een PUT of PATCH) heeft geen body
                if (response.StatusCode == HttpStatusCode.NoContent)
                    return ToolResultaat<T>.Ok(default);

                var data = await response.Content.ReadFromJsonAsync<T>();
                return ToolResultaat<T>.Ok(data);
            }
            catch (HttpRequestException)
            {
                return ToolResultaat<T>.Fout("De CardVault-API is niet bereikbaar. Draait de API?");
            }
        }
    }
}
