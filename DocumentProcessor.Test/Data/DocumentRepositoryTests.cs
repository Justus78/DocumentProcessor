using DocumentProcessor.Data;
using DocumentProcessor.Data.Repositories;
using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Models;
using Microsoft.EntityFrameworkCore;
using static DocumentProcessor.Dtos.DocumentDtos;
using Xunit;

namespace DocumentProcessor.Test.Data
{
    public class DocumentRepositoryTests
    {
        // ============================================================
        // TEST DATABASE
        // ============================================================
        //
        // Every instance of this test class gets its own context.
        //
        // xUnit creates a new instance of the test class for each test,
        // so each test gets a completely separate in-memory database.
        //
        // This is important because we don't want data from one test
        // affecting another test.
        // ============================================================

        private readonly DocumentDbContext _context;

        // ============================================================
        // REPOSITORY UNDER TEST
        // ============================================================
        //
        // This is the REAL DocumentRepository.
        //
        // Unlike our service tests, we are not mocking the repository
        // because the repository itself is what we are testing.
        //
        // The repository receives our in-memory EF Core context.
        // ============================================================

        private readonly DocumentRepository _repository;


        // ============================================================
        // TEST CONSTRUCTOR
        // ============================================================
        //
        // xUnit runs this constructor before each test.
        //
        // This means every test automatically receives:
        //
        //     1. A brand-new in-memory database
        //     2. A brand-new DbContext
        //     3. A brand-new DocumentRepository
        //
        // We therefore don't need to repeat that setup inside every
        // test.
        // ============================================================

        public DocumentRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<DocumentDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new DocumentDbContext(options);

            _repository = new DocumentRepository(_context);
        }


        // ============================================================
        // TEST: CREATE
        // ============================================================
        //
        // Verifies that CreateAsync adds a document to the database.
        // ============================================================

        [Fact]
        public async Task CreateAsync_AddsDocumentToDatabase()
        {
            // Arrange

            var document = new Document
            {
                Id = Guid.NewGuid(),
                FileName = "test.pdf",
                UploadedAt = DateTime.UtcNow,
                Status = DocumentStatus.Processing
            };


            // Act

            // CreateAsync adds the document to EF's change tracker.
            var result = await _repository.CreateAsync(document);

            // SaveChangesAsync actually writes the tracked entity
            // to our in-memory database.
            await _repository.SaveChangesAsync();


            // Assert

            Assert.NotNull(result);

            var savedDocument = await _context.Documents.FirstOrDefaultAsync(d => d.Id == document.Id);

            Assert.NotNull(savedDocument);

            Assert.Equal(
                "test.pdf",
                savedDocument.FileName);
        } // end test


        // ============================================================
        // TEST: GET BY ID
        // ============================================================
        //
        // Verifies that GetByIdAsync returns the correct document
        // when the document exists.
        // ============================================================

        [Fact]
        public async Task GetByIdAsync_ReturnsDocument_WhenDocumentExists()
        {
            // Arrange

            var document = new Document
            {
                Id = Guid.NewGuid(),
                FileName = "invoice.pdf",
                UploadedAt = DateTime.UtcNow,
                Status = DocumentStatus.Completed
            };

            // Add a document directly to the database.
            //
            // We do this because we are testing GetByIdAsync.
            // We don't want to use CreateAsync here because that would
            // also be testing CreateAsync.
            _context.Documents.Add(document);

            await _context.SaveChangesAsync();


            // Act

            var result = await _repository.GetByIdAsync(document.Id);


            // Assert

            Assert.NotNull(result);

            Assert.Equal(
                document.Id,
                result.Id);

            Assert.Equal(
                "invoice.pdf",
                result.FileName);

            Assert.Equal(
                DocumentStatus.Completed,
                result.Status);
        } // end test


        // ============================================================
        // TEST: GET BY ID - DOCUMENT DOES NOT EXIST
        // ============================================================
        //
        // Verifies that GetByIdAsync returns null when no document
        // exists with the requested ID.
        // ============================================================

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenDocumentDoesNotExist()
        {
            // Arrange

            var missingId = Guid.NewGuid();


            // Act

            var result = await _repository.GetByIdAsync(missingId);


            // Assert

            Assert.Null(result);
        } // end test


        // ============================================================
        // TEST: GET BY ID - INCLUDES METADATA
        // ============================================================
        //
        // GetByIdAsync contains:
        //
        //     .Include(d => d.Metadata)
        //
        // This test verifies that metadata is actually loaded along
        // with the document.
        // ============================================================

        [Fact]
        public async Task GetByIdAsync_IncludesMetadata()
        {
            // Arrange

            var documentId = Guid.NewGuid();

            var document = new Document
            {
                Id = documentId,
                FileName = "invoice.pdf",
                UploadedAt = DateTime.UtcNow,
                Status = DocumentStatus.Completed
            };

            var metadata = new DocumentMetadata
            {
                DocumentId = documentId,
                DocumentType = "Invoice",
                InvoiceNumber = "12345"
            };

            document.Metadata = metadata;

            _context.Documents.Add(document);

            await _context.SaveChangesAsync();


            // Act

            var result = await _repository.GetByIdAsync(documentId);


            // Assert

            Assert.NotNull(result);

            Assert.NotNull(result.Metadata);

            Assert.Equal(
                "Invoice",
                result.Metadata.DocumentType);

            Assert.Equal(
                "12345",
                result.Metadata.InvoiceNumber);
        } // end test


        // ============================================================
        // TEST: GET DOCUMENTS
        // ============================================================
        //
        // Verifies that GetDocumentsAsync returns all documents when
        // the requested page is large enough to contain them all.
        // ============================================================

        [Fact]
        public async Task GetDocumentsAsync_ReturnsAllDocuments()
        {
            // Arrange

            var documents = new List<Document>
            {
                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "invoice1.pdf",
                    UploadedAt = DateTime.UtcNow.AddMinutes(-3),
                    Status = DocumentStatus.Completed
                },

                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "invoice2.pdf",
                    UploadedAt = DateTime.UtcNow.AddMinutes(-2),
                    Status = DocumentStatus.Completed
                },

                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "report.pdf",
                    UploadedAt = DateTime.UtcNow.AddMinutes(-1),
                    Status = DocumentStatus.Processing
                }
            };

            _context.Documents.AddRange(documents);

            await _context.SaveChangesAsync();


            var query = new DocumentQueryDto
            {
                Page = 1,
                PageSize = 10
            };


            // Act

            var result = await _repository.GetDocumentsAsync(query);


            // Assert

            Assert.Equal(
                3,
                result.TotalCount);

            Assert.Equal(
                3,
                result.Documents.Count);

            Assert.Contains(
                result.Documents,
                d => d.FileName == "invoice1.pdf");

            Assert.Contains(
                result.Documents,
                d => d.FileName == "invoice2.pdf");

            Assert.Contains(
                result.Documents,
                d => d.FileName == "report.pdf");
        } // end test


        // ============================================================
        // TEST: PAGINATION
        // ============================================================
        //
        // We have five documents:
        //
        //     document5
        //     document4
        //     document3
        //     document2
        //     document1
        //
        // The repository sorts by UploadedAt DESCENDING.
        //
        // With:
        //
        //     Page = 2
        //     PageSize = 2
        //
        // We expect:
        //
        // Page 1:
        //     document5
        //     document4
        //
        // Page 2:
        //     document3
        //     document2
        //
        // Page 3:
        //     document1
        // ============================================================

        [Fact]
        public async Task GetDocumentsAsync_ReturnsCorrectPageOfDocuments()
        {
            // Arrange

            var documents = new List<Document>
            {
                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "document1.pdf",
                    UploadedAt = new DateTime(2026, 8, 1)
                },

                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "document2.pdf",
                    UploadedAt = new DateTime(2026, 8, 2)
                },

                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "document3.pdf",
                    UploadedAt = new DateTime(2026, 8, 3)
                },

                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "document4.pdf",
                    UploadedAt = new DateTime(2026, 8, 4)
                },

                new Document
                {
                    Id = Guid.NewGuid(),
                    FileName = "document5.pdf",
                    UploadedAt = new DateTime(2026, 8, 5)
                }
            };

            await _context.Documents.AddRangeAsync(documents);

            await _context.SaveChangesAsync();


            // Create our pagination query.

            var query = new DocumentQueryDto
            {
                Page = 2,
                PageSize = 2
            };


            // Act

            var result = await _repository.GetDocumentsAsync(query);


            // Assert

            // TotalCount should represent the TOTAL number of
            // matching documents, not just the number returned
            // for this page.

            Assert.Equal(
                5,
                result.TotalCount);


            // Page 2 with a PageSize of 2 should contain exactly
            // two documents.

            Assert.Equal(
                2,
                result.Documents.Count);


            // Because the repository sorts by UploadedAt descending,
            // the second page should contain document3 and document2.

            Assert.Equal(
                "document3.pdf",
                result.Documents[0].FileName);

            Assert.Equal(
                "document2.pdf",
                result.Documents[1].FileName);
        } // end test

        // ============================================================
        // TEST: FILTER BY STATUS
        // ============================================================
        //
        // Verifies that GetDocumentsAsync only returns documents that
        // match the requested DocumentStatus.
        //
        // We create three documents:
        //
        //     invoice1.pdf -> Completed
        //     invoice2.pdf -> Completed
        //     report.pdf   -> Processing
        //
        // Then we ask for:
        //
        //     Status = Completed
        //
        // We should receive only invoice1.pdf and invoice2.pdf.
        //
        // TotalCount should also be 2 because there are only two
        // documents matching the filter.
        // ============================================================

        [Fact]
        public async Task GetDocumentsAsync_FiltersByStatus()
        {
            // ========================================================
            // Arrange
            // ========================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "invoice1.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "invoice2.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "report.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Processing
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            // Create a query that only asks for Completed documents.

            var query = new DocumentQueryDto
            {
                Page = 1,
                PageSize = 10,
                Status = DocumentStatus.Completed
            };


            // ========================================================
            // Act
            // ========================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ========================================================
            // Assert
            // ========================================================

            // There should be two documents matching the filter.

            Assert.Equal(
                2,
                result.TotalCount);

            Assert.Equal(
                2,
                result.Documents.Count);


            // Both returned documents should have Completed status.

            Assert.All(
                result.Documents,
                document =>
                    Assert.Equal(
                        DocumentStatus.Completed,
                        document.Status));


            // Make sure the Processing document wasn't returned.

            Assert.DoesNotContain(
                result.Documents,
                document =>
                    document.FileName == "report.pdf");
        } // end test

        // ============================================================
        // TEST: FILTER BY FILE NAME
        // ============================================================
        //
        // Verifies that GetDocumentsAsync can search documents by
        // filename.
        //
        // We create:
        //
        //     invoice1.pdf
        //     invoice2.pdf
        //     report.pdf
        //
        // Then search for:
        //
        //     "invoice"
        //
        // Both invoice documents should be returned, while report.pdf
        // should not be returned.
        //
        // This also verifies that Contains() is being used rather than
        // requiring an exact filename match.
        // ============================================================

        [Fact]
        public async Task GetDocumentsAsync_FiltersByFileName()
        {
            // ========================================================
            // Arrange
            // ========================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "invoice1.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "invoice2.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "report.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Processing
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            // Search for filenames containing "invoice".

            var query = new DocumentQueryDto
            {
                Page = 1,
                PageSize = 10,
                FileName = "invoice"
            };


            // ========================================================
            // Act
            // ========================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ========================================================
            // Assert
            // ========================================================

            Assert.Equal(
                2,
                result.TotalCount);

            Assert.Equal(
                2,
                result.Documents.Count);


            // Every returned document should contain "invoice" in
            // its filename.

            Assert.All(
                result.Documents,
                document =>
                    Assert.Contains(
                        "invoice",
                        document.FileName,
                        StringComparison.OrdinalIgnoreCase));


            // report.pdf should not be returned.

            Assert.DoesNotContain(
                result.Documents,
                document =>
                    document.FileName == "report.pdf");
        }  // end test

        // ============================================================
        // TEST: FILTER BY FROM DATE
        // ============================================================
        //
        // Verifies that documents uploaded BEFORE the requested
        // FromDate are excluded.
        //
        // Documents:
        //
        //     document1 -> August 1
        //     document2 -> August 2
        //     document3 -> August 3
        //
        // FromDate:
        //
        //     August 2
        //
        // Expected:
        //
        //     document2
        //     document3
        //
        // document1 should be excluded.
        // ============================================================

        [Fact]
        public async Task GetDocumentsAsync_FiltersByFromDate()
        {
            // ========================================================
            // Arrange
            // ========================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document1.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document2.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document3.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            var query = new DocumentQueryDto
            {
                Page = 1,
                PageSize = 10,
                FromDate = new DateTime(2026, 8, 2)
            };


            // ========================================================
            // Act
            // ========================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ========================================================
            // Assert
            // ========================================================

            Assert.Equal(
                2,
                result.TotalCount);

            Assert.Equal(
                2,
                result.Documents.Count);


            // August 1 should not be included.

            Assert.DoesNotContain(
                result.Documents,
                document =>
                    document.FileName == "document1.pdf");


            // August 2 should be included because the repository
            // uses >= for FromDate.

            Assert.Contains(
                result.Documents,
                document =>
                    document.FileName == "document2.pdf");


            // August 3 should also be included.

            Assert.Contains(
                result.Documents,
                document =>
                    document.FileName == "document3.pdf");
        } // end test

        // ============================================================
        // TEST: FILTER BY TO DATE
        // ============================================================
        //
        // Verifies that documents uploaded AFTER the requested ToDate
        // are excluded.
        //
        // Documents:
        //
        //     document1 -> August 1
        //     document2 -> August 2
        //     document3 -> August 3
        //
        // ToDate:
        //
        //     August 2
        //
        // Expected:
        //
        //     document1
        //     document2
        //
        // document3 should be excluded.
        // ============================================================

        [Fact]
        public async Task GetDocumentsAsync_FiltersByToDate()
        {
            // ========================================================
            // Arrange
            // ========================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document1.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document2.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document3.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            var query = new DocumentQueryDto
            {
                Page = 1,
                PageSize = 10,
                ToDate = new DateTime(2026, 8, 2)
            };


            // ========================================================
            // Act
            // ========================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ========================================================
            // Assert
            // ========================================================

            Assert.Equal(
                2,
                result.TotalCount);

            Assert.Equal(
                2,
                result.Documents.Count);


            // August 1 should be included.

            Assert.Contains(
                result.Documents,
                document =>
                    document.FileName == "document1.pdf");


            // August 2 should be included because the repository
            // uses <= for ToDate.

            Assert.Contains(
                result.Documents,
                document =>
                    document.FileName == "document2.pdf");


            // August 3 should NOT be included.

            Assert.DoesNotContain(
                result.Documents,
                document =>
                    document.FileName == "document3.pdf");
        } // end test

        [Fact]
        public async Task GetDocumentsAsync_FiltersAndPaginatesCorrectly()
        {
            // ============================================================
            // Arrange
            // ============================================================
            //
            // We create five documents:
            //
            //   document5 - Completed
            //   document4 - Processing
            //   document3 - Completed
            //   document2 - Completed
            //   document1 - Processing
            //
            // We will filter for Completed documents.
            //
            // That means there should be 3 matching documents total.
            //
            // Then we request:
            //
            //     Page = 1
            //     PageSize = 2
            //
            // Therefore:
            //
            //     TotalCount = 3
            //     Documents.Count = 2
            //
            // ============================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document1.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Processing
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document2.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document3.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document4.pdf",
            UploadedAt = new DateTime(2026, 8, 4),
            Status = DocumentStatus.Processing
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document5.pdf",
            UploadedAt = new DateTime(2026, 8, 5),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            // ============================================================
            // Create the query
            // ============================================================
            //
            // Only Completed documents should be considered.
            //
            // There are 3 Completed documents:
            //
            //     document5
            //     document3
            //     document2
            //
            // Page 1 with PageSize 2 should therefore return:
            //
            //     document5
            //     document3
            //
            // ============================================================

            var query = new DocumentQueryDto
            {
                Status = DocumentStatus.Completed,
                Page = 1,
                PageSize = 2
            };


            // ============================================================
            // Act
            // ============================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ============================================================
            // Assert
            // ============================================================
            //
            // There are three Completed documents in the database.
            //
            // TotalCount should therefore be 3 even though pagination
            // only returned two documents.
            // ============================================================

            Assert.Equal(3, result.TotalCount);

            Assert.Equal(2, result.Documents.Count);


            // ============================================================
            // Verify the correct documents were returned
            // ============================================================

            Assert.Equal(
                "document5.pdf",
                result.Documents[0].FileName);

            Assert.Equal(
                "document3.pdf",
                result.Documents[1].FileName);


            // ============================================================
            // Verify that the filter actually worked
            // ============================================================
            //
            // Every returned document should have Completed status.
            // ============================================================

            Assert.All(
                result.Documents,
                document =>
                    Assert.Equal(
                        DocumentStatus.Completed,
                        document.Status));
        }// end test

        // ============================================================
        // TEST: UPDATE
        // ============================================================
        //
        // Verifies that UpdateAsync correctly updates an existing
        // document.
        //
        // We first create a document in the database.
        //
        // Then we modify its properties.
        //
        // Finally, we call UpdateAsync and SaveChangesAsync.
        //
        // The database should contain the updated values.
        // ============================================================

        [Fact]
        public async Task UpdateAsync_UpdatesExistingDocument()
        {
            // ========================================================
            // Arrange
            // ========================================================

            var document = new Document
            {
                Id = Guid.NewGuid(),
                FileName = "original.pdf",
                UploadedAt = new DateTime(2026, 8, 1),
                Status = DocumentStatus.Processing
            };

            _context.Documents.Add(document);

            await _context.SaveChangesAsync();


            // ========================================================
            // Modify the document
            // ========================================================

            document.FileName = "updated.pdf";
            document.Status = DocumentStatus.Completed;


            // ========================================================
            // Act
            // ========================================================

            await _repository.UpdateAsync(document);

            await _repository.SaveChangesAsync();


            // ========================================================
            // Assert
            // ========================================================

            var updatedDocument = await _context.Documents.FirstOrDefaultAsync(d => d.Id == document.Id);

            Assert.NotNull(updatedDocument);

            Assert.Equal(
                "updated.pdf",
                updatedDocument.FileName);

            Assert.Equal(
                DocumentStatus.Completed,
                updatedDocument.Status);
        } // end test

        [Fact]
        public async Task GetDocumentsAsync_SortsByFileNameAscending()
        {
            // ============================================================
            // Arrange
            // ============================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "zebra.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "apple.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "middle.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            var query = new DocumentQueryDto
            {
                SortBy = "filename",
                SortDescending = false,
                Page = 1,
                PageSize = 10
            };


            // ============================================================
            // Act
            // ============================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ============================================================
            // Assert
            // ============================================================

            Assert.Equal(3, result.Documents.Count);

            Assert.Equal(
                "apple.pdf",
                result.Documents[0].FileName);

            Assert.Equal(
                "middle.pdf",
                result.Documents[1].FileName);

            Assert.Equal(
                "zebra.pdf",
                result.Documents[2].FileName);
        } // end test

        [Fact]
        public async Task GetDocumentsAsync_SortsByFileNameDescending()
        {
            // ============================================================
            // Arrange
            // ============================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "zebra.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "apple.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "middle.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            var query = new DocumentQueryDto
            {
                SortBy = "filename",
                SortDescending = true,
                Page = 1,
                PageSize = 10
            };


            // ============================================================
            // Act
            // ============================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ============================================================
            // Assert
            // ============================================================

            Assert.Equal(3, result.Documents.Count);

            Assert.Equal(
                "zebra.pdf",
                result.Documents[0].FileName);

            Assert.Equal(
                "middle.pdf",
                result.Documents[1].FileName);

            Assert.Equal(
                "apple.pdf",
                result.Documents[2].FileName);
        } // end test

        [Fact]
        public async Task GetDocumentsAsync_SortsByUploadedAtAscending()
        {
            // ============================================================
            // Arrange
            // ============================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document3.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document1.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document2.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            var query = new DocumentQueryDto
            {
                SortBy = "uploadedat",
                SortDescending = false,
                Page = 1,
                PageSize = 10
            };


            // ============================================================
            // Act
            // ============================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ============================================================
            // Assert
            // ============================================================

            Assert.Equal(3, result.Documents.Count);

            Assert.Equal(
                "document1.pdf",
                result.Documents[0].FileName);

            Assert.Equal(
                "document2.pdf",
                result.Documents[1].FileName);

            Assert.Equal(
                "document3.pdf",
                result.Documents[2].FileName);
        }  // end test

        [Fact]
        public async Task GetDocumentsAsync_SortsByUploadedAtDescending()
        {
            // ============================================================
            // Arrange
            // ============================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document1.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document3.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "document2.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            var query = new DocumentQueryDto
            {
                SortBy = "uploadedat",
                SortDescending = true,
                Page = 1,
                PageSize = 10
            };


            // ============================================================
            // Act
            // ============================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ============================================================
            // Assert
            // ============================================================

            Assert.Equal(3, result.Documents.Count);

            Assert.Equal(
                "document3.pdf",
                result.Documents[0].FileName);

            Assert.Equal(
                "document2.pdf",
                result.Documents[1].FileName);

            Assert.Equal(
                "document1.pdf",
                result.Documents[2].FileName);
        } // end test

        [Fact]
        public async Task GetDocumentsAsync_FiltersByStatusAndFileName()
        {
            // ============================================================
            // Arrange
            // ============================================================

            var documents = new List<Document>
    {
        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "invoice-001.pdf",
            UploadedAt = new DateTime(2026, 8, 1),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "invoice-002.pdf",
            UploadedAt = new DateTime(2026, 8, 2),
            Status = DocumentStatus.Processing
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "invoice-003.pdf",
            UploadedAt = new DateTime(2026, 8, 3),
            Status = DocumentStatus.Completed
        },

        new Document
        {
            Id = Guid.NewGuid(),
            FileName = "report.pdf",
            UploadedAt = new DateTime(2026, 8, 4),
            Status = DocumentStatus.Completed
        }
    };

            await _context.Documents.AddRangeAsync(documents);
            await _context.SaveChangesAsync();


            // ============================================================
            // Create the query
            // ============================================================

            var query = new DocumentQueryDto
            {
                Status = DocumentStatus.Completed,
                FileName = "invoice",
                Page = 1,
                PageSize = 10
            };


            // ============================================================
            // Act
            // ============================================================

            var result = await _repository.GetDocumentsAsync(query);


            // ============================================================
            // Assert
            // ============================================================

            // Only two documents should match BOTH filters:
            //
            // invoice-001 -> Completed
            // invoice-003 -> Completed

            Assert.Equal(2, result.TotalCount);

            Assert.Equal(2, result.Documents.Count);


            // Verify the correct documents were returned.

            Assert.Contains(
                result.Documents,
                document => document.FileName == "invoice-001.pdf");

            Assert.Contains(
                result.Documents,
                document => document.FileName == "invoice-003.pdf");


            // Make sure the Processing invoice was excluded.

            Assert.DoesNotContain(
                result.Documents,
                document => document.FileName == "invoice-002.pdf");


            // Make sure the Completed report was excluded because
            // it doesn't match the filename filter.

            Assert.DoesNotContain(
                result.Documents,
                document => document.FileName == "report.pdf");
        } // end test


        // ============================================================
        // DISPOSE
        // ============================================================
        //
        // The DbContext implements IDisposable.
        //
        // Disposing it after each test ensures that database resources
        // are cleaned up.
        // ============================================================

        [Fact]
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}