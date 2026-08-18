using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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
        public DbSet<DocumentAnalysis> DocumentAnalyses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================================
            // Document Metadata
            // ============================================================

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

            // ============================================================
            // Document Analysis
            // ============================================================

            modelBuilder.Entity<Document>()
                .HasOne(d => d.Analysis)
                .WithOne(a => a.Document)
                .HasForeignKey<DocumentAnalysis>(a => a.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DocumentAnalysis>()
                .Property(a => a.Total)
                .HasPrecision(18, 2);

            // Store KeyInformation as JSON
            modelBuilder.Entity<DocumentAnalysis>()
                .Property(a => a.KeyInformation)
                .HasConversion(
                    value => System.Text.Json.JsonSerializer.Serialize(
                        value,
                        (System.Text.Json.JsonSerializerOptions?)null),

                    value => System.Text.Json.JsonSerializer.Deserialize<List<string>>(
                        value,
                        (System.Text.Json.JsonSerializerOptions?)null)
                        ?? new List<string>())
                .Metadata.SetValueComparer(
                    new ValueComparer<List<string>>(
                        (c1, c2) => c1!.SequenceEqual(c2!),
                        c => c.Aggregate(
                            0,
                            (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
                        c => c.ToList()));
        } // end on model creating
    } // end context
} // end namespace