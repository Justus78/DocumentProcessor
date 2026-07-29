
using DocumentProcessor.Models;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Mappers
{
    public static class DocumentMapper
    {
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
            };
        } // end end document summary mapper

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
            };
        }
    } // end mapper
} // end namespace
