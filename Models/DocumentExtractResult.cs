using DocumentProcessor.Dtos;

namespace DocumentProcessor.Models
{
    /// <summary>
    /// Represents the result of processing an uploaded document.
    /// Contains both the extracted data and metadata about the processing job.
    /// </summary>
    public class DocumentExtractionResult
    {
        public Guid DocumentId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public int PageCount { get; set; }

        public DateTime? ProcessedAt { get; set; }

        public long ProcessingTimeMs { get; set; }

        public string ExtractedText { get; set; } = string.Empty;

        public DocumentMetadataDto Metadata { get; set; } = new();

        public DocumentAnalysisResult? Analysis { get; set; }
    }
}