namespace TaskManagement.API.Middleware
{
    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string? Details { get; set; }
        public IDictionary<string, string[]>? Errors { get; set; }
    }
}