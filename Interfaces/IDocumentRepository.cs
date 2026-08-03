using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Models;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Interfaces
{
    public interface IDocumentRepository
    {
        Task<Document> CreateAsync(Document document);
        Task UpdateAsync(Document document);
        Task<Document?> GetByIdAsync(Guid id);
        Task<(List<Document> Documents, int TotalCount)> GetDocumentsAsync(DocumentQueryDto query);
        Task SaveChangesAsync();
    }
}
