namespace DocumentProcessor.Models
{
    /// <summary>
    /// Configuration settings used by the OpenAI document analysis service.
    /// </summary>
    public class OpenAIOptions
    {
        /// <summary>
        /// The OpenAI API key.
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// The OpenAI model used for document analysis.
        /// </summary>
        public string Model { get; set; } = string.Empty;
    }
}