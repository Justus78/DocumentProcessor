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

        public async Task<(List<Document> Documents, int TotalCount)> GetDocumentsAsync( int page, int pageSize)
        {
            var query = _context.Documents
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var documents = await query
                .OrderByDescending(d => d.UploadedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (documents, totalCount);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


    }
}
