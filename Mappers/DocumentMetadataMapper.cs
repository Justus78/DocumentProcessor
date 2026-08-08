using DocumentProcessor.Dtos;
using DocumentProcessor.Models;

namespace DocumentProcessor.Mappers
{
    /// <summary>
    /// Maps DocumentMetadata entities to DTOs and vice versa.
    /// </summary>
    public static class DocumentMetadataMapper
    {
        // ============================================================
        // Entity Creation
        // ============================================================

        /// <summary>
        /// Creates a DocumentMetadata entity from a metadata DTO.
        /// Used before persisting metadata to the database.
        /// </summary>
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

        // ============================================================
        // DTO Mapping
        // ============================================================

        /// <summary>
        /// Maps a DocumentMetadata entity to a DTO.
        /// Used when returning metadata in API responses.
        /// </summary>
        public static DocumentMetadataDto ToDto(this DocumentMetadata metadata)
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
    }
}