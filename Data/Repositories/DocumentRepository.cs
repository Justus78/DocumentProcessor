using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Interfaces;
using DocumentProcessor.Models;
using Microsoft.EntityFrameworkCore;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Data.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly DocumentDbContext _context;

        public DocumentRepository(DocumentDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // Create
        // ============================================================
        public async Task<Document> CreateAsync(Document document)
        {
            await _context.Documents.AddAsync(document);

            return document;
        }

        // ============================================================
        // Update
        // ============================================================
        public Task UpdateAsync(Document document)
        {
            _context.Documents.Update(document);

            return Task.CompletedTask;
        }

        // ============================================================
        // Get By Id
        // ============================================================
        public async Task<Document?> GetByIdAsync(Guid id)
        {
            return await _context.Documents
                .Include(d => d.Metadata)
                .Include(d => d.Analysis)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        // ============================================================
        // Get Documents
        // ============================================================
        public async Task<(List<Document> Documents, int TotalCount)> GetDocumentsAsync(DocumentQueryDto query)
        {
            var documents = _context.Documents
                .Include(d => d.Metadata)
                .Include (d => d.Analysis)
                .AsQueryable();

            if (query.Status.HasValue)
            {
                documents = documents
                    .Where(d => d.Status == query.Status);
            }

            if (!string.IsNullOrWhiteSpace(query.FileName))
            {
                documents = documents
                    .Where(d => d.FileName.Contains(query.FileName));
            }

            if (query.FromDate.HasValue)
            {
                documents = documents
                    .Where(d => d.UploadedAt >= query.FromDate);
            }

            if (query.ToDate.HasValue)
            {
                documents = documents
                    .Where(d => d.UploadedAt <= query.ToDate);
            }

            var totalCount = await documents.CountAsync();

            documents = query.SortBy?.ToLowerInvariant() switch
            {
                "filename" => query.SortDescending
                    ? documents.OrderByDescending(d => d.FileName)
                    : documents.OrderBy(d => d.FileName),

                "status" => query.SortDescending
                    ? documents.OrderByDescending(d => d.Status)
                    : documents.OrderBy(d => d.Status),

                "uploadedat" => query.SortDescending
                    ? documents.OrderByDescending(d => d.UploadedAt)
                    : documents.OrderBy(d => d.UploadedAt),

                _ => documents.OrderByDescending(d => d.UploadedAt)
            };

            var results = await documents
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return (results, totalCount);
        }
        // ============================================================
        // Save Changes
        // ============================================================
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}