using DocumentProcessor.Interfaces;
using DocumentProcessor.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentProcessor.Data.Repositories
{
    public class DocumentMetadataRepository : IDocumentMetadataRepository
    {
        private readonly DocumentDbContext _context;

        public DocumentMetadataRepository(DocumentDbContext context)
        {
            _context = context;
        }


        public async Task<DocumentMetadata> CreateAsync(DocumentMetadata metadata)
        {
           _context.Metadata.Add(metadata);

            await _context.SaveChangesAsync();

            return metadata;
        }

        public async Task<List<DocumentMetadata>> GetAllMetaDataAsync()
        {
            return await _context.Metadata.ToListAsync();
        }

        public async Task<DocumentMetadata?> GetByIdAsync(Guid id)
        {
            return await _context.Metadata.FindAsync(id);
        }
    }
}
