namespace DocumentProcessor.Dtos.Responses
{
    public class DocumentMetadataDto
    {
        public Guid DocumentId { get; set; }
        public string DocumentType { get; set; } = "Unknown";
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
        public int EstimatedReadingTimeMinutes { get; set; }
        public string? DateFound { get; set; }
        public decimal? AmountFound { get; set; }
        public string? InvoiceNumber { get; set; }
    } // end dto
} // end namespace
