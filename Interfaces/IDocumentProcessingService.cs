using DocumentProcessor.Dtos.Responses;
using DocumentProcessor.Models;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Interfaces
{
    public interface IDocumentProcessingService
    {
        Task<DocumentExtractionResult> Process(DocumentSubmittedDto dto);
        Task<PagedResultDto<DocumentSummaryDto>> GetAllDocumentsAsync(int page, int pageSize);
        public Task<DocumentDetailDto?> GetDocumentDetails(Guid id);
    }
}
