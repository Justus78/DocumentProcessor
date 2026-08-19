using DocumentProcessor.Dtos;
using DocumentProcessor.Models;
using static DocumentProcessor.Dtos.DocumentDtos;
using static DocumentProcessor.Mappers.DocumentAnalysisResultMapper;

namespace DocumentProcessor.Mappers
{
    /// <summary>
    /// Maps Document entities to DTOs and vice versa.
    /// Also contains helper methods for updating the state
    /// of a Document during its processing lifecycle.
    /// </summary>
    public static class DocumentMapper
    {
        // ============================================================
        // Entity Creation
        // ============================================================

        /// <summary>
        /// Creates a new Document entity from the uploaded document.
        /// New documents always begin in the Processing state.
        /// </summary>
        public static Document CreateDocument(DocumentSubmittedDto dto)
        {
            return new Document
            {
                Id = Guid.NewGuid(),
                FileName = dto.File.FileName,
                UploadedAt = DateTime.UtcNow,
                Status = DocumentStatus.Processing
            };
        }

        // ============================================================
        // Entity Updates
        // ============================================================

        /// <summary>
        /// Updates the tracked Document after successful processing.
        /// </summary>
        public static void UpdateAfterProcessing(
            Document document,
            DocumentExtractionResult result,
            long processingTime)
        {
            var processedAt = DateTime.UtcNow;

            document.Status = DocumentStatus.Completed;
            document.ExtractedText = result.ExtractedText;
            document.PageCount = result.PageCount;
            document.ProcessedAt = processedAt;
            document.ProcessingTimeMs = processingTime;
        }

        /// <summary>
        /// Updates the tracked Document when processing fails.
        /// </summary>
        public static void UpdateAfterFailure(
            Document document,
            Exception exception)
        {
            document.Status = DocumentStatus.Failed;
            document.ErrorMesssage = exception.Message;
        }

        // ============================================================
        // DTO Mapping
        // ============================================================

        /// <summary>
        /// Maps a Document entity to a lightweight summary DTO.
        /// Used by the Get All Documents endpoint.
        /// </summary>
        public static DocumentSummaryDto MapToDocumentSummary(this Document document)
        {
            return new DocumentSummaryDto
            {
                Id = document.Id,
                FileName = document.FileName,
                ProcessedAt = document.ProcessedAt,
                PageCount = document.PageCount,
                Status = document.Status,
                ProcessingTimeMs = document.ProcessingTimeMs,

                // Display the document type if metadata exists.
                DocumentType = document.Metadata?.DocumentType
            };
        }

        /// <summary>
        /// Maps a Document entity to a detailed DTO.
        /// Used by the Get Document By Id endpoint.
        /// </summary>
        public static DocumentDetailDto MapToDocumentDetail(this Document document)
        {
            return new DocumentDetailDto
            {
                Id = document.Id,
                FileName = document.FileName,
                ProcessedAt = document.ProcessedAt,
                PageCount = document.PageCount,
                Status = document.Status,
                ProcessingTimeMs = document.ProcessingTimeMs,
                ExtractedText = document.ExtractedText,

                Metadata = document.Metadata?.ToDto(),
                Analysis = document.Analysis?.MapToAnalysisResult(),
            };
        }
    }
}