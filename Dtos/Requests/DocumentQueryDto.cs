using DocumentProcessor.Models;

namespace DocumentProcessor.Dtos.Requests
{
    /// <summary>
    /// Defines filtering, sorting, and pagination options for retrieving documents.
    /// </summary>
    public class DocumentQueryDto
    {
        /// <summary>
        /// Filters documents by their processing status.
        /// </summary>
        public DocumentStatus? Status { get; set; }


        /// <summary>
        /// Filters documents by filename.
        /// Partial filename matching is supported.
        /// </summary>
        public string? FileName { get; set; }


        /// <summary>
        /// Returns documents uploaded on or after this date.
        /// </summary>
        public DateTime? FromDate { get; set; }


        /// <summary>
        /// Returns documents uploaded on or before this date.
        /// </summary>
        public DateTime? ToDate { get; set; }


        /// <summary>
        /// Specifies the property used to sort the results.
        /// </summary>
        public string SortBy { get; set; } = "uploadedat";


        /// <summary>
        /// Determines whether results are sorted in descending order.
        /// Defaults to true.
        /// </summary>
        public bool SortDescending { get; set; } = true;


        /// <summary>
        /// Specifies the page number to retrieve.
        /// Defaults to page 1.
        /// </summary>
        public int Page { get; set; } = 1;


        /// <summary>
        /// Specifies the maximum number of documents returned per page.
        /// Defaults to 10.
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}