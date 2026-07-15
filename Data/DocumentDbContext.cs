using Microsoft.EntityFrameworkCore;
using DocumentProcessor.Models;

namespace DocumentProcessor.Data
{

    public class DocumentDbContext : DbContext
    {
        public DocumentDbContext(
            DbContextOptions<DocumentDbContext> options)
            : base(options)
        {

        }

        public DbSet<Document> Documents { get; set; }
    }

}
