namespace DocumentProcessor.Models
{
    /// Represents a standardized error response returned by the API.
    /// Instead of returning different error formats throughout the application,
    /// every unexpected error will return this object.
    public class ApiErrorResponse
    {
        /// The HTTP status code associated with the error.
        /// Example: 500
        public int StatusCode { get; set; }

        /// A friendly message that is safe to return to clients.
        /// We avoid exposing internal exception details.
        public string Message { get; set; } = string.Empty;

        /// A unique identifier that can be used to correlate
        /// client errors with server logs.
        public string TraceId { get; set; } = string.Empty;

        /// The UTC time when the error occurred.
        /// Using UTC avoids timezone issues.
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
