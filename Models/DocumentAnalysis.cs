namespace DocumentProcessor.Models
{
    /// <summary>
    /// Represents AI-generated analysis of a processed document.
    /// </summary>
    public class DocumentAnalysis
    {
        public Guid Id { get; set; }

        public Guid DocumentId { get; set; }

        public string DocumentType { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public string? InvoiceNumber { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public string? Vendor { get; set; }

        public string? Customer { get; set; }

        public decimal? Total { get; set; }

        public List<string> KeyInformation { get; set; } = new();

        public Document Document { get; set; } = null!;
    }
}