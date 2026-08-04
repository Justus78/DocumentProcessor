using DocumentProcessor.Dtos;

namespace DocumentProcessor.Interfaces
{
    public interface IDocumentMetadataService
    {
        DocumentMetadataDto ExtractMetadata(string text);
    }
}
