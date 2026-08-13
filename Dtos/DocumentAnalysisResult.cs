
namespace DocumentProcessor.Dtos
{
    /// <summary>
    /// Represents the structured result of AI analysis performed
    /// on an extracted document.
    /// </summary>
    public class DocumentAnalysisResult
    {
        /// <summary>
        /// Gets or sets the document type identified by the AI.
        /// </summary>
        public string DocumentType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a concise summary of the document.
        /// </summary>
        public string Summary { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the invoice number identified in the document,
        /// if applicable.
        /// </summary>
        public string? InvoiceNumber { get; set; }

        /// <summary>
        /// Gets or sets the invoice date identified in the document,
        /// if applicable.
        /// </summary>
        public DateTime? InvoiceDate { get; set; }

        /// <summary>
        /// Gets or sets the vendor or sender identified in the document.
        /// </summary>
        public string? Vendor { get; set; }

        /// <summary>
        /// Gets or sets the customer or recipient identified in the document.
        /// </summary>
        public string? Customer { get; set; }

        /// <summary>
        /// Gets or sets the total monetary amount identified in the document,
        /// if applicable.
        /// </summary>
        public decimal? Total { get; set; }

        /// <summary>
        /// Gets or sets important pieces of information identified in
        /// the document.
        /// </summary>
        public List<string> KeyInformation { get; set; } = new();
    }
}