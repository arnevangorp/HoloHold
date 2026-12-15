using HoloHold.Core.Models;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Net.Http.Json;

namespace HoloHold.Core.Tools
{
    public class CustomerTool : HoloHoldApiTool
    {
        public CustomerTool(IConfiguration config) : base(config)
        {
        }

        // GET api/customers?email=
        [Description("Looks up an existing customer by email address. Returns null when no customer has this email.")]
        public async Task<CustomerModel?> GetCustomerByEmailAsync(
            [Description("Email address of the customer")] string email)
        {
            var (customer, _) = await SendAsync<CustomerModel>(() => HttpClient.GetAsync($"customers?email={Uri.EscapeDataString(email.Trim())}"));
            return customer;
        }

        // POST api/customers
        [Description("Registers a new customer. Ask for first name, last name and email (phone number is optional) before calling this. " +
                     "Returns the new customer, or a text starting with 'Error:' (e.g. when the email already exists).")]
        public async Task<object> RegisterCustomerAsync(
            [Description("First name")] string firstName,
            [Description("Last name")] string lastName,
            [Description("Email address")] string email,
            [Description("Phone number, optional")] string? phoneNumber = null)
        {
            var customer = new CreateCustomerModel
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber
            };

            var (created, error) = await SendAsync<CustomerModel>(() => HttpClient.PostAsJsonAsync("customers", customer));
            return (object?)created ?? error ?? "Error: unknown";
        }

        // GET api/customers/{customerId}/reservations
        [Description("Gets all reservations of a customer, with their cards, pickup date, pickup code and total price. Give the result in JSON syntax.")]
        public async Task<List<ReservationModel>> GetCustomerReservationsAsync(
            [Description("Id of the customer")] int customerId)
        {
            var (reservations, _) = await SendAsync<List<ReservationModel>>(() => HttpClient.GetAsync($"customers/{customerId}/reservations"));
            return reservations ?? new List<ReservationModel>();
        }
    }
}
