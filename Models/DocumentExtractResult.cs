namespace DocumentProcessor.Models
{
    public class DocumentExtractionResult
    {
        public string FileName { get; set; } = string.Empty;

        public int PageCount { get; set; }

        public string ExtractedText { get; set; } = string.Empty;
    }
}
