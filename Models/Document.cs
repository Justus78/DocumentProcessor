namespace DocumentProcessor.Models
{
    public class Document
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public DocumentStatus Status { get; set; } 
        public int PageCount { get; set; }
        public string ExtractedText { get; set; } = string.Empty;
        public long ProcessingTimeMs { get; set; }
        public string? ErrorMesssage { get; set; }

        // Navigation property to document metadata
        public DocumentMetadata? Metadata { get; set; }
        // Navigation Property to document analysis
        public DocumentAnalysis? Analysis { get; set; }

    }
}
