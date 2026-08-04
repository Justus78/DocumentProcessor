namespace DocumentProcessor.Dtos
{
    public class DocumentMetadataDto
    {
        public Guid DocumentId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
        public int EstimatedReadingTimeMinutes { get; set; }
        public string? InvoiceNumber { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public string? DateFound { get; set; }
    }
}
