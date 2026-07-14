namespace DocumentProcessor.Models
{
    /// <summary>
    /// Stores configuration settings related to document processing.
    /// Keeping these values in a class allows ASP.NET to inject them wherever needed.
    /// </summary>
    public class DocumentProcessingOptions
    {
        /// <summary>
        /// Maximum allowed upload size in megabytes.
        /// </summary>
        public int MaxFileSizeMB { get; set; }


        /// <summary>
        /// List of file extensions that are allowed.
        /// Example: .pdf
        /// </summary>
        public List<string> AllowedExtensions { get; set; } = new();
    }
}
