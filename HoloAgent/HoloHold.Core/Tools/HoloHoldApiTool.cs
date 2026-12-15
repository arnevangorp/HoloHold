using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;

namespace HoloHold.Core.Tools
{
    // Base class for the tools: one HttpClient to the HoloHold API and one way to handle its answers.
    // The tools give the data straight to the agent (like the search tool in the first version),
    // because the agent copies plain data into its JSON much better than a wrapper object.
    public abstract class HoloHoldApiTool
    {
        protected readonly HttpClient HttpClient;

        protected HoloHoldApiTool(IConfiguration config)
        {
            var url = config["HoloHoldApi:Url"]
                ?? throw new InvalidOperationException("HoloHoldApi:Url is missing in appsettings.json.");

            HttpClient = new HttpClient { BaseAddress = new Uri(url) };
        }

        // Data when the call worked, otherwise the error message of the API
        // (e.g. "Not enough stock for Charizard ex (151): 1 left.")
        protected static async Task<(T? Data, string? Error)> SendAsync<T>(Func<Task<HttpResponseMessage>> call)
        {
            try
            {
                using var response = await call();

                if (!response.IsSuccessStatusCode)
                {
                    var message = (await response.Content.ReadAsStringAsync()).Trim().Trim('"');

                    if (string.IsNullOrWhiteSpace(message))
                    {
                        message = response.StatusCode == HttpStatusCode.NotFound
                            ? "Not found."
                            : $"The HoloHold API returned error {(int)response.StatusCode}.";
                    }

                    return (default, "Error: " + message);
                }

                // 204 No Content (DELETE) has no body
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return (default, null);
                }

                return (await response.Content.ReadFromJsonAsync<T>(), null);
            }
            catch (HttpRequestException)
            {
                return (default, "Error: the HoloHold API can't be reached. Is it running?");
            }
        }

        // The bot gets dates as text, the API wants a DateOnly
        protected static bool TryParseDate(string? text, out DateOnly date) =>
            DateOnly.TryParseExact(text, "yyyy-MM-dd", out date);
    }
}
