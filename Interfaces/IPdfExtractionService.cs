using DocumentProcessor.Models;

namespace DocumentProcessor.Interfaces
{
    public interface IPdfExtractionService
    {
        DocumentExtractionResult Extract(Stream pdfStream, string fileName, Guid documentId,
            long processingTimeMs);
    }
}
