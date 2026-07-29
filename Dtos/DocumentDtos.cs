using DocumentProcessor.Models;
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

        } // dto

        public class UpdateDocumentDto
        {
            [Required]
            Guid Id { get; set; }
            public string FileName { get; set; } = string.Empty;
            public DateTime UploadedAt { get; set; }
            public DateTime ProcessedAt { get; set; }
            public DocumentStatus Status { get; set; }
            public long ProcessingTimeMs { get; set; }
        }

        public class DocumentReturnDto
        {
            [Required]  
            public Guid Id { get; set; }
            public string FileName { get; set; } = string.Empty;
        }
    } // end class
} // end namespace
