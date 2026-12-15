using HoloHold.Core.Models;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;

namespace HoloHold.Core.Tools
{
    // Base class for the tools: one HttpClient to the HoloHold API and one way to handle its answers.
    public abstract class HoloHoldApiTool
    {
        protected readonly HttpClient HttpClient;

        protected HoloHoldApiTool(IConfiguration config)
        {
            var url = config["HoloHoldApi:Url"]
                ?? throw new InvalidOperationException("HoloHoldApi:Url is missing in appsettings.json.");

            HttpClient = new HttpClient { BaseAddress = new Uri(url) };
        }

        protected static async Task<ToolResult<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> call)
        {
            try
            {
                using var response = await call();

                if (!response.IsSuccessStatusCode)
                {
                    // The API returns its own message, e.g. "Not enough stock for Charizard ex (151): 1 left."
                    var message = (await response.Content.ReadAsStringAsync()).Trim().Trim('"');

                    if (string.IsNullOrWhiteSpace(message))
                    {
                        message = response.StatusCode == HttpStatusCode.NotFound
                            ? "Not found."
                            : $"The HoloHold API returned error {(int)response.StatusCode}.";
                    }

                    return ToolResult<T>.Fail(message);
                }

                // 204 No Content (DELETE) has no body
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return ToolResult<T>.Ok(default);
                }

                return ToolResult<T>.Ok(await response.Content.ReadFromJsonAsync<T>());
            }
            catch (HttpRequestException)
            {
                return ToolResult<T>.Fail("The HoloHold API can't be reached. Is it running?");
            }
        }

        // The bot gets dates as text, the API wants a DateOnly
        protected static bool TryParseDate(string? text, out DateOnly date) =>
            DateOnly.TryParseExact(text, "yyyy-MM-dd", out date);
    }
}
