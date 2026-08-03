using DocumentProcessor.Models;

namespace DocumentProcessor.Dtos.Requests
{
    public class DocumentQueryDto
    {
        public DocumentStatus? Status { get; set; }

        public string? FileName { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string? SortBy { get; set; }

        public bool SortDescending { get; set; } = true;

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
