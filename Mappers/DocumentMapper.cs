
using DocumentProcessor.Models;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Mappers
{
    public static class DocumentMapper
    {
        public static DocumentSummaryDto MapToDocumentSummary(Document document)
        {
            return new DocumentSummaryDto
            {
                Id = document.Id,
                FileName = document.FileName,
                ProcessedAt = document.ProcessedAt,
                PageCount = document.PageCount,
                Status = document.Status,
                ProcessingTimeMs = document.ProcessingTimeMs,
            };
        }
    } // end mapper
} // end namespace
