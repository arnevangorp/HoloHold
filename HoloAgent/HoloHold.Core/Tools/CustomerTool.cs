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
        [Description("Looks up an existing customer by email address. Success is false when no customer has this email.")]
        public async Task<ToolResult<CustomerModel>> GetCustomerByEmailAsync(
            [Description("Email address of the customer")] string email)
        {
            return await SendAsync<CustomerModel>(() => HttpClient.GetAsync($"customers?email={Uri.EscapeDataString(email.Trim())}"));
        }

        // POST api/customers
        [Description("Registers a new customer. Ask for first name, last name and email (phone number is optional) before calling this.")]
        public async Task<ToolResult<CustomerModel>> RegisterCustomerAsync(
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

            return await SendAsync<CustomerModel>(() => HttpClient.PostAsJsonAsync("customers", customer));
        }

        // GET api/customers/{customerId}/reservations
        [Description("Gets all reservations of a customer, with their cards, pickup date, pickup code and total price.")]
        public async Task<ToolResult<List<ReservationModel>>> GetCustomerReservationsAsync(
            [Description("Id of the customer")] int customerId)
        {
            return await SendAsync<List<ReservationModel>>(() => HttpClient.GetAsync($"customers/{customerId}/reservations"));
        }
    }
}
