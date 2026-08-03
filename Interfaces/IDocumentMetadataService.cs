using DocumentProcessor.Dtos.Responses;

namespace DocumentProcessor.Interfaces
{
    public interface IDocumentMetadataService
    {
        DocumentMetadataDto ExtractMetadata(string text);
    }
}
