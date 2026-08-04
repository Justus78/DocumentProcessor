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
        public DbSet<DocumentMetadata> Metadata { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DocumentMetadata>()
                .HasKey(m => m.DocumentId);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.Metadata)
                .WithOne(m => m.Document)
                .HasForeignKey<DocumentMetadata>(m => m.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DocumentMetadata>()
                .Property(m => m.InvoiceTotal)
                .HasPrecision(18, 2);
        }
    }

}
