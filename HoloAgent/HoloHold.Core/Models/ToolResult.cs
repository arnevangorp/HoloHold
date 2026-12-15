namespace HoloHold.Core.Models
{
    // What a tool gives back to the agent. With Error the agent can tell the customer WHY
    // something failed (e.g. "Not enough stock") instead of just getting nothing.
    public class ToolResult<T>
    {
        public bool Success { get; set; }
        public string? Error { get; set; }
        public T? Data { get; set; }

        public static ToolResult<T> Ok(T? data) => new() { Success = true, Data = data };
        public static ToolResult<T> Fail(string error) => new() { Success = false, Error = error };
    }
}
