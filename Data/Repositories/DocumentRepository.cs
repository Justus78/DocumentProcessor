using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Interfaces;
using DocumentProcessor.Mappers;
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


        public async Task<Document> CreateAsync(Document document)
        {
            _context.Documents.Add(document);

            await _context.SaveChangesAsync();

            return document;
        }


        public async Task UpdateAsync(Document document)
        {
            _context.Documents.Update(document);

            await _context.SaveChangesAsync();
        }


        public async Task<Document?> GetByIdAsync(Guid id)
        {
            return await _context.Documents
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        //public async Task<List<Document>> GetAllDocuments()
        //{
        //    // return lost of document entities to the document processing service
        //    return await _context.Documents.ToListAsync();            
        //}

        public async Task<(List<Document> Documents, int TotalCount)> GetDocumentsAsync(DocumentQueryDto query)
        {
            var documents = _context.Documents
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


            documents = documents
                .OrderByDescending(d => d.UploadedAt);


            var results = await documents
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();


            return (results, totalCount);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


    }
}
