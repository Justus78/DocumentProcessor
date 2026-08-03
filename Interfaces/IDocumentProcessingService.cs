using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Dtos.Responses;
using DocumentProcessor.Models;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Interfaces
{
    public interface IDocumentProcessingService
    {
        Task<DocumentExtractionResult> Process(DocumentSubmittedDto dto);
        Task<PagedResultDto<DocumentSummaryDto>> GetAllDocumentsAsync(DocumentQueryDto query);
        public Task<DocumentDetailDto?> GetDocumentDetails(Guid id);
    }
}
