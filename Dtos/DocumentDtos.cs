using DocumentProcessor.Models;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace DocumentProcessor.Dtos
{
    public class DocumentDtos
    {
        public class DocumentSubmittedDto 
        {
            public Guid DocumentId = Guid.NewGuid();

            [Required]
            public IFormFile File { get; set; }

        } // end dto

        public class UpdateDocumentDto
        {
            [Required]
            Guid Id { get; set; }
            public string FileName { get; set; } = string.Empty;
            public DateTime UploadedAt { get; set; }
            public DateTime ProcessedAt { get; set; }
            public DocumentStatus Status { get; set; }
            public long ProcessingTimeMs { get; set; }
        } // end dto

        public class DocumentSummaryDto
        {
            [Required]  
            public Guid Id { get; set; }
            public string FileName { get; set; } = string.Empty;
            public DateTime? ProcessedAt { get; set; }
            public DocumentStatus Status { get; set; }
            public int PageCount { get; set; }
            public long ProcessingTimeMs { get; set; }
            public string DocumentType { get; set; } = string.Empty;
        } // end dto

        public class DocumentDetailDto
        {
            [Required]
            public Guid Id { get; set; }
            public string FileName { get; set; } = string.Empty;
            public DateTime? ProcessedAt { get; set; }
            public DocumentStatus Status { get; set; }
            public int PageCount { get; set; }
            public long ProcessingTimeMs { get; set; }
            public string? ExtractedText { get; set; }
            public DocumentMetadataDto? Metadata { get; set; }

        }

    } // end class
} // end namespace
