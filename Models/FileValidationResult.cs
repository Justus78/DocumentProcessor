namespace DocumentProcessor.Models
{
    /// <summary>
    /// Represents the result of validating an uploaded file.
    /// </summary>
    public class FileValidationResult
    {
        /// <summary>
        /// Indicates whether validation passed.
        /// </summary>
        public bool IsValid { get; set; }


        /// <summary>
        /// Contains the reason validation failed.
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
