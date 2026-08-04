using DocumentProcessor.Dtos;
using DocumentProcessor.Dtos.Metadata;
using DocumentProcessor.Models;

namespace DocumentProcessor.Mappers
{
    public static class DocumentMetadataMapper
    {
        public static DocumentMetadataDto ToDto(DocumentMetadata metadata)
        {
            return new DocumentMetadataDto
            {
                DocumentId = metadata.DocumentId,
                DocumentType = metadata.DocumentType,
                WordCount = metadata.WordCount,
                CharacterCount = metadata.CharacterCount,
                EstimatedReadingTimeMinutes = metadata.EstimatedReadingTimeMinutes,
                InvoiceNumber = metadata.InvoiceNumber,
                InvoiceTotal = metadata.InvoiceTotal,
                DateFound = metadata.DateFound
            };
        }

        public static DocumentMetadata ToEntity(DocumentMetadataDto dto)
        {
            return new DocumentMetadata
            {
                DocumentId = dto.DocumentId,
                DocumentType = dto.DocumentType,
                WordCount = dto.WordCount,
                CharacterCount = dto.CharacterCount,
                EstimatedReadingTimeMinutes = dto.EstimatedReadingTimeMinutes,
                InvoiceNumber = dto.InvoiceNumber,
                InvoiceTotal = dto.InvoiceTotal,
                DateFound = dto.DateFound
            };
        }
    }
}
