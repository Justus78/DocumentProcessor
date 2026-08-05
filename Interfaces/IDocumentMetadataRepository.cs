using DocumentProcessor.Models;

namespace DocumentProcessor.Interfaces
{
    public interface IDocumentMetadataRepository
    {
        Task<DocumentMetadata> CreateAsync(DocumentMetadata metadata);
        Task<List<DocumentMetadata>> GetAllMetaDataAsync();
        Task<DocumentMetadata?> GetByIdAsync(Guid id);
    }
}
