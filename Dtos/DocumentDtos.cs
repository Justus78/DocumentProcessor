using DocumentProcessor.Models;
using System.ComponentModel.DataAnnotations;

namespace DocumentProcessor.Dtos
{
    /// <summary>
    /// Contains data transfer objects used by the document processing API.
    /// </summary>
    public class DocumentDtos
    {
        /// <summary>
        /// Represents a document submitted for processing.
        /// </summary>
        public class DocumentSubmittedDto
        {
            /// <summary>
            /// Gets the unique identifier assigned to the submitted document.
            /// </summary>
            public Guid DocumentId { get; set; } = Guid.NewGuid();

            /// <summary>
            /// Gets or sets the PDF file to be processed.
            /// </summary>
            [Required]
            public IFormFile File { get; set; } = null!;

        } // end dto


        /// <summary>
        /// Represents the data used to update an existing document.
        /// </summary>
        public class UpdateDocumentDto
        {
            /// <summary>
            /// Gets or sets the unique identifier of the document.
            /// </summary>
            [Required]
            public Guid Id { get; set; }

            /// <summary>
            /// Gets or sets the document filename.
            /// </summary>
            public string FileName { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the date and time the document was uploaded.
            /// </summary>
            public DateTime UploadedAt { get; set; }

            /// <summary>
            /// Gets or sets the date and time the document was processed.
            /// </summary>
            public DateTime ProcessedAt { get; set; }

            /// <summary>
            /// Gets or sets the current processing status of the document.
            /// </summary>
            public DocumentStatus Status { get; set; }

            /// <summary>
            /// Gets or sets the amount of time required to process
            /// the document, measured in milliseconds.
            /// </summary>
            public long ProcessingTimeMs { get; set; }

        } // end dto


        /// <summary>
        /// Represents a summary of a processed document.
        /// </summary>
        public class DocumentSummaryDto
        {
            /// <summary>
            /// Gets or sets the unique identifier of the document.
            /// </summary>
            [Required]
            public Guid Id { get; set; }

            /// <summary>
            /// Gets or sets the document filename.
            /// </summary>
            public string FileName { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the date and time the document was processed.
            /// </summary>
            public DateTime? ProcessedAt { get; set; }

            /// <summary>
            /// Gets or sets the current processing status.
            /// </summary>
            public DocumentStatus Status { get; set; }

            /// <summary>
            /// Gets or sets the number of pages in the document.
            /// </summary>
            public int PageCount { get; set; }

            /// <summary>
            /// Gets or sets the document processing time in milliseconds.
            /// </summary>
            public long ProcessingTimeMs { get; set; }

            /// <summary>
            /// Gets or sets the detected document type.
            /// </summary>
            public string DocumentType { get; set; } = string.Empty;

        } // end dto


        /// <summary>
        /// Represents detailed information about a document,
        /// including extracted text and metadata.
        /// </summary>
        public class DocumentDetailDto
        {
            /// <summary>
            /// Gets or sets the unique identifier of the document.
            /// </summary>
            [Required]
            public Guid Id { get; set; }

            /// <summary>
            /// Gets or sets the document filename.
            /// </summary>
            public string FileName { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the date and time the document was processed.
            /// </summary>
            public DateTime? ProcessedAt { get; set; }

            /// <summary>
            /// Gets or sets the current processing status.
            /// </summary>
            public DocumentStatus Status { get; set; }

            /// <summary>
            /// Gets or sets the number of pages in the document.
            /// </summary>
            public int PageCount { get; set; }

            /// <summary>
            /// Gets or sets the document processing time in milliseconds.
            /// </summary>
            public long ProcessingTimeMs { get; set; }

            /// <summary>
            /// Gets or sets the text extracted from the document.
            /// </summary>
            public string? ExtractedText { get; set; }

            /// <summary>
            /// Gets or sets the metadata extracted from the document.
            /// </summary>
            public DocumentMetadataDto? Metadata { get; set; }

        } // end dto

    } // end class
} // end namespace