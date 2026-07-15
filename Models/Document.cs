namespace DocumentProcessor.Models
{
    public class Document
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public string ExtractedText { get; set; } = string.Empty;
        public long ProcessingTimeMs { get; set; }
    }
}
