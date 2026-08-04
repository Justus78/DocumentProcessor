namespace DocumentProcessor.Models
{

    /// Stores extracted metadata for a document.
    /// Each document has exactly one metadata record.
    public class DocumentMetadata
    {
        // Primary Key AND Foreign Key to Document.
        public Guid DocumentId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
        public int EstimatedReadingTimeMinutes { get; set; }
        public string? InvoiceNumber { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public string? DateFound { get; set; }

        // Navigation property back to the document.
        public Document Document { get; set; } = null!;
    }
}