using DocumentProcessor.Models;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Interfaces
{
    public interface IDocumentProcessingService
    {
        Task<DocumentExtractionResult> Process(DocumentSubmittedDto dto);
        Task<List<DocumentSummaryDto>> GetAllDocumentsAsync();
        public Task<DocumentDetailDto?> GetDocumentDetails(Guid id);
    }
}
