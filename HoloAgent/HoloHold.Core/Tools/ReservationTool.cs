using HoloHold.Core.Models;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Net.Http.Json;

namespace HoloHold.Core.Tools
{
    public class ReservationTool : HoloHoldApiTool
    {
        private const string DateError = "Error: invalid pickup date, use the format yyyy-MM-dd.";

        public ReservationTool(IConfiguration config) : base(config)
        {
        }

        // GET api/reservations/{pickupCode}
        [Description("Gets one reservation by its pickup code (e.g. 'HH-4K7P'). Guests use this to look up their reservation. " +
                     "Returns null when the pickup code doesn't exist. Give the result in JSON syntax.")]
        public async Task<ReservationModel?> GetReservationAsync(
            [Description("Pickup code, e.g. 'HH-4K7P'")] string pickupCode)
        {
            var (reservation, _) = await SendAsync<ReservationModel>(() => HttpClient.GetAsync($"reservations/{Uri.EscapeDataString(pickupCode.Trim())}"));
            return reservation;
        }

        // POST api/reservations
        [Description("Reserves one or more cards. Give a customerId for a registered customer (5% discount for more than 1 card), " +
                     "or a guestName for a guest. The API stores the current price, lowers the stock and returns the reservation with the pickup code, " +
                     "or a text starting with 'Error:' (e.g. not enough stock). Give the result in JSON syntax.")]
        public async Task<object> CreateReservationAsync(
            [Description("Pickup date in format yyyy-MM-dd, today or later")] string pickupDate,
            [Description("The cards to reserve, each with cardId and quantity")] List<ReservationLineInputModel> lines,
            [Description("Id of the registered customer. Leave empty for a guest.")] int? customerId = null,
            [Description("Name of the guest. Only when there is no customerId.")] string? guestName = null,
            [Description("Optional remark of the customer, e.g. 'in a toploader please'")] string? remark = null)
        {
            if (!TryParseDate(pickupDate, out var date))
            {
                return DateError;
            }

            var reservation = new CreateReservationModel
            {
                CustomerId = customerId,
                GuestName = guestName,
                PickupDate = date,
                Remark = remark,
                Lines = lines
            };

            var (created, error) = await SendAsync<ReservationModel>(() => HttpClient.PostAsJsonAsync("reservations", reservation));
            return (object?)created ?? error ?? "Error: unknown";
        }

        // PUT api/reservations/{pickupCode}
        [Description("Changes a reservation. Only pass what changes: the pickup date, the remark and/or cards " +
                     "(new card = added, existing card = new quantity, quantity 0 = removed). " +
                     "Returns the changed reservation, or a text starting with 'Error:'. Give the result in JSON syntax.")]
        public async Task<object> UpdateReservationAsync(
            [Description("Pickup code of the reservation")] string pickupCode,
            [Description("New pickup date in format yyyy-MM-dd")] string? pickupDate = null,
            [Description("New remark")] string? remark = null,
            [Description("Cards to add, change or remove (quantity 0)")] List<ReservationLineInputModel>? lines = null)
        {
            DateOnly? date = null;
            if (!string.IsNullOrWhiteSpace(pickupDate))
            {
                if (!TryParseDate(pickupDate, out var parsed))
                {
                    return DateError;
                }
                date = parsed;
            }

            var changes = new UpdateReservationModel { PickupDate = date, Remark = remark, Lines = lines };

            var (updated, error) = await SendAsync<ReservationModel>(() =>
                HttpClient.PutAsJsonAsync($"reservations/{Uri.EscapeDataString(pickupCode.Trim())}", changes));
            return (object?)updated ?? error ?? "Error: unknown";
        }

        // DELETE api/reservations/{pickupCode}
        [Description("Cancels a reservation: it is deleted and the cards go back in stock. Ask the customer to confirm first.")]
        public async Task<string> CancelReservationAsync(
            [Description("Pickup code of the reservation")] string pickupCode)
        {
            var (_, error) = await SendAsync<object>(() => HttpClient.DeleteAsync($"reservations/{Uri.EscapeDataString(pickupCode.Trim())}"));
            return error ?? "The reservation is cancelled and the cards are back in stock.";
        }
    }
}
