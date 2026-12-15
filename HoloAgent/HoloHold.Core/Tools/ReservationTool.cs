using HoloHold.Core.Models;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Net.Http.Json;

namespace HoloHold.Core.Tools
{
    public class ReservationTool : HoloHoldApiTool
    {
        private const string DateError = "Invalid pickup date, use the format yyyy-MM-dd.";

        public ReservationTool(IConfiguration config) : base(config)
        {
        }

        // GET api/reservations/{pickupCode}
        [Description("Gets one reservation by its pickup code (e.g. 'HH-4K7P'). Guests use this to look up their reservation.")]
        public async Task<ToolResult<ReservationModel>> GetReservationAsync(
            [Description("Pickup code, e.g. 'HH-4K7P'")] string pickupCode)
        {
            return await SendAsync<ReservationModel>(() => HttpClient.GetAsync($"reservations/{Uri.EscapeDataString(pickupCode.Trim())}"));
        }

        // POST api/reservations
        [Description("Reserves one or more cards. Give a customerId for a registered customer (5% discount for more than 1 card), " +
                     "or a guestName for a guest. The API stores the current price, lowers the stock and returns the pickup code.")]
        public async Task<ToolResult<ReservationModel>> CreateReservationAsync(
            [Description("Pickup date in format yyyy-MM-dd, today or later")] string pickupDate,
            [Description("The cards to reserve, each with cardId and quantity")] List<ReservationLineInputModel> lines,
            [Description("Id of the registered customer. Leave empty for a guest.")] int? customerId = null,
            [Description("Name of the guest. Only when there is no customerId.")] string? guestName = null,
            [Description("Optional remark of the customer, e.g. 'in a toploader please'")] string? remark = null)
        {
            if (!TryParseDate(pickupDate, out var date))
            {
                return ToolResult<ReservationModel>.Fail(DateError);
            }

            var reservation = new CreateReservationModel
            {
                CustomerId = customerId,
                GuestName = guestName,
                PickupDate = date,
                Remark = remark,
                Lines = lines
            };

            return await SendAsync<ReservationModel>(() => HttpClient.PostAsJsonAsync("reservations", reservation));
        }

        // PUT api/reservations/{pickupCode}
        [Description("Changes a reservation. Only pass what changes: the pickup date, the remark and/or cards " +
                     "(new card = added, existing card = new quantity, quantity 0 = removed).")]
        public async Task<ToolResult<ReservationModel>> UpdateReservationAsync(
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
                    return ToolResult<ReservationModel>.Fail(DateError);
                }
                date = parsed;
            }

            var changes = new UpdateReservationModel { PickupDate = date, Remark = remark, Lines = lines };

            return await SendAsync<ReservationModel>(() =>
                HttpClient.PutAsJsonAsync($"reservations/{Uri.EscapeDataString(pickupCode.Trim())}", changes));
        }

        // DELETE api/reservations/{pickupCode}
        [Description("Cancels a reservation: it is deleted and the cards go back in stock. Ask the customer to confirm first.")]
        public async Task<ToolResult<bool>> CancelReservationAsync(
            [Description("Pickup code of the reservation")] string pickupCode)
        {
            var result = await SendAsync<bool>(() => HttpClient.DeleteAsync($"reservations/{Uri.EscapeDataString(pickupCode.Trim())}"));
            return result.Success ? ToolResult<bool>.Ok(true) : result;
        }
    }
}
