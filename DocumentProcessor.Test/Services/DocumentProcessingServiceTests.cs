using DocumentProcessor.Dtos;
using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Infrastructure.Exceptions;
using DocumentProcessor.Interfaces;
using DocumentProcessor.Models;
using DocumentProcessor.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.IO;
using Xunit;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Test.Services
{
    public class DocumentProcessingServiceTests
    {
        // ============================================================
        // MOCK DEPENDENCIES
        // ============================================================
        //
        // DocumentProcessingService depends on several other classes:
        //
        //     IPdfExtractionService
        //     IFileValidationService
        //     ILogger
        //     IDocumentRepository
        //     IDocumentMetadataService
        //     IDocumentMetadataRepository
        //     IDocumentAnalysisService
        //
        // When unit testing DocumentProcessingService, we DON'T want
        // to use the real implementations of these dependencies.
        //
        // Instead, Moq lets us create fake versions of those
        // dependencies and control how they behave during the test.
        // ============================================================

        private readonly Mock<IPdfExtractionService> _pdfService = new();
        private readonly Mock<IFileValidationService> _fileValidator = new();
        private readonly Mock<ILogger<DocumentProcessingService>> _logger = new();
        private readonly Mock<IDocumentRepository> _documentRepository = new();
        private readonly Mock<IDocumentMetadataRepository> _documentMetadataRepository = new();
        private readonly Mock<IDocumentMetadataService> _documentMetadataService = new();
        private readonly Mock<IDocumentAnalysisService> _documentAnalysisService = new();

        // ============================================================
        // SERVICE UNDER TEST
        // ============================================================

        private readonly DocumentProcessingService _service;

        // ============================================================
        // TEST CONSTRUCTOR
        // ============================================================
        //
        // This constructor runs before each test.
        //
        // We create a fresh DocumentProcessingService and give it
        // our mocked dependencies.
        // ============================================================

        public DocumentProcessingServiceTests()
        {
            _service = new DocumentProcessingService(
                _pdfService.Object,
                _fileValidator.Object,
                _logger.Object,
                _documentRepository.Object,
                _documentMetadataService.Object,
                _documentMetadataRepository.Object,
                _documentAnalysisService.Object);
        }

        // ============================================================
        // HELPER: SUCCESSFUL AI ANALYSIS
        // ============================================================
        //
        // Every successful processing test eventually reaches:
        //
        //     _documentAnalysisService.AnalyzeAsync(...)
        //
        // Because this is a mocked service, we need to tell it what
        // to return.
        //
        // This helper keeps us from repeating the same Moq setup in
        // every successful test.
        // ============================================================

        private void SetupSuccessfulAnalysis()
        {
            var analysis = new DocumentAnalysisResult
            {
                DocumentType = "Invoice",
                Summary = "Test invoice",
                InvoiceNumber = "12345",
                InvoiceDate = new DateTime(2026, 8, 3),
                Vendor = "Test Vendor",
                Customer = "Test Customer",
                Total = 1300.00m,
                KeyInformation = new List<string>
                {
                    "Payment terms: Due on Receipt"
                }
            };

            _documentAnalysisService
                .Setup(x => x.AnalyzeAsync(It.IsAny<string>()))
                .ReturnsAsync(analysis);
        }

        // ============================================================
        // TEST: INVALID FILE
        // ============================================================

        [Fact]
        public async Task Process_WithInvalidFile_ThrowsDocumentValidationException()
        {
            // ========================================================
            // ARRANGE
            // ========================================================

            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ========================================================
            // CONFIGURE THE MOCK VALIDATOR
            // ========================================================

            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Invalid PDF file."
                });

            // ========================================================
            // ACT
            // ========================================================

            var exception = await Assert.ThrowsAsync<DocumentValidationException>(
                () => _service.Process(dto));

            // ========================================================
            // ASSERT
            // ========================================================

            Assert.Equal(
                "Invalid PDF file.",
                exception.Message);

            _documentRepository.Verify(
                x => x.CreateAsync(It.IsAny<Document>()),
                Times.Never);
        }

        // ============================================================
        // TEST: VALID FILE RETURNS EXTRACTION RESULT
        // ============================================================

        [Fact]
        public async Task Process_WithValidFile_ReturnsExtractionResult()
        {
            // ============================================================
            // Arrange
            // ============================================================

            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // Mock the file validator
            // ------------------------------------------------------------

            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Mock the PDF extraction service
            // ------------------------------------------------------------

            var extractionResult = new DocumentExtractionResult
            {
                FileName = "test.pdf",
                PageCount = 1,
                ExtractedText = "Invoice No 12345",
                ProcessedAt = DateTime.UtcNow
            };

            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Returns(extractionResult);

            // ------------------------------------------------------------
            // Mock the metadata extraction service
            // ------------------------------------------------------------

            var metadataDto = new DocumentMetadataDto
            {
                DocumentType = "Invoice",
                WordCount = 3,
                CharacterCount = 18,
                EstimatedReadingTimeMinutes = 1,
                InvoiceNumber = "12345"
            };

            _documentMetadataService
                .Setup(x => x.ExtractMetadata(It.IsAny<string>()))
                .Returns(metadataDto);

            // ------------------------------------------------------------
            // Mock AI analysis
            // ------------------------------------------------------------

            SetupSuccessfulAnalysis();

            // ------------------------------------------------------------
            // Mock repositories
            // ------------------------------------------------------------

            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _documentMetadataRepository
                .Setup(x => x.CreateAsync(It.IsAny<DocumentMetadata>()))
                .ReturnsAsync((DocumentMetadata metadata) => metadata);

            // ============================================================
            // ACT
            // ============================================================

            var result = await _service.Process(dto);

            // ============================================================
            // ASSERT
            // ============================================================

            Assert.NotNull(result);

            Assert.Equal("test.pdf", result.FileName);
            Assert.Equal(1, result.PageCount);
            Assert.Equal("Invoice No 12345", result.ExtractedText);

            Assert.NotEqual(Guid.Empty, result.DocumentId);

            Assert.NotNull(result.Metadata);
            Assert.Equal("Invoice", result.Metadata.DocumentType);
            Assert.Equal("12345", result.Metadata.InvoiceNumber);

            Assert.NotNull(result.Analysis);
            Assert.Equal("Invoice", result.Analysis.DocumentType);
            Assert.Equal("12345", result.Analysis.InvoiceNumber);
        }

        // ============================================================
        // TEST: PDF EXTRACTION FAILURE
        // ============================================================

        [Fact]
        public async Task Process_WhenPdfExtractionFails_UpdatesDocumentAsFailedAndRethrows()
        {
            // ============================================================
            // Arrange
            // ============================================================

            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // Configure the file validator
            // ------------------------------------------------------------

            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Configure the document repository
            // ------------------------------------------------------------

            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // ------------------------------------------------------------
            // Configure the PDF extraction service
            // ------------------------------------------------------------

            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Throws(new InvalidOperationException("PDF extraction failed."));

            // ============================================================
            // Act
            // ============================================================

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.Process(dto));

            // ============================================================
            // Assert
            // ============================================================

            Assert.Equal(
                "PDF extraction failed.",
                exception.Message);

            _documentRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        // ============================================================
        // TEST: CREATES DOCUMENT
        // ============================================================

        [Fact]
        public async Task Process_WithValidFile_CreatesDocument()
        {
            // ============================================================
            // ARRANGE
            // ============================================================

            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // Make the file validator report SUCCESS.
            // ------------------------------------------------------------

            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Mock the PDF extraction service.
            // ------------------------------------------------------------

            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Returns(new DocumentExtractionResult
                {
                    FileName = "test.pdf",
                    PageCount = 1,
                    ExtractedText = "Test document",
                    ProcessedAt = DateTime.UtcNow
                });

            // ------------------------------------------------------------
            // Mock metadata extraction.
            // ------------------------------------------------------------

            _documentMetadataService
                .Setup(x => x.ExtractMetadata(It.IsAny<string>()))
                .Returns(new DocumentMetadataDto
                {
                    DocumentType = "Unknown",
                    WordCount = 2,
                    CharacterCount = 13,
                    EstimatedReadingTimeMinutes = 1
                });

            // ------------------------------------------------------------
            // Mock AI analysis.
            // ------------------------------------------------------------

            SetupSuccessfulAnalysis();

            // ------------------------------------------------------------
            // Mock repository operations.
            // ------------------------------------------------------------

            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _documentMetadataRepository
                .Setup(x => x.CreateAsync(It.IsAny<DocumentMetadata>()))
                .ReturnsAsync((DocumentMetadata metadata) => metadata);

            // ============================================================
            // ACT
            // ============================================================

            await _service.Process(dto);

            // ============================================================
            // ASSERT
            // ============================================================

            _documentRepository.Verify(
                x => x.CreateAsync(It.IsAny<Document>()),
                Times.Once);
        }

        // ============================================================
        // TEST: CREATES DOCUMENT METADATA
        // ============================================================

        [Fact]
        public async Task Process_WithValidFile_CreatesDocumentMetadata()
        {
            // ============================================================
            // ARRANGE
            // ============================================================

            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // Configure file validation
            // ------------------------------------------------------------

            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Configure PDF extraction
            // ------------------------------------------------------------

            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Returns(new DocumentExtractionResult
                {
                    FileName = "test.pdf",
                    PageCount = 1,
                    ExtractedText = "Invoice No 12345",
                    ProcessedAt = DateTime.UtcNow
                });

            // ------------------------------------------------------------
            // Configure metadata extraction
            // ------------------------------------------------------------

            var metadataDto = new DocumentMetadataDto
            {
                DocumentType = "Invoice",
                WordCount = 3,
                CharacterCount = 18,
                EstimatedReadingTimeMinutes = 1,
                InvoiceNumber = "12345"
            };

            _documentMetadataService
                .Setup(x => x.ExtractMetadata(It.IsAny<string>()))
                .Returns(metadataDto);

            // ------------------------------------------------------------
            // Configure AI analysis
            // ------------------------------------------------------------

            SetupSuccessfulAnalysis();

            // ------------------------------------------------------------
            // Configure document repository
            // ------------------------------------------------------------

            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // ------------------------------------------------------------
            // Configure metadata repository
            // ------------------------------------------------------------

            _documentMetadataRepository
                .Setup(x => x.CreateAsync(It.IsAny<DocumentMetadata>()))
                .ReturnsAsync((DocumentMetadata metadata) => metadata);

            // ============================================================
            // ACT
            // ============================================================

            await _service.Process(dto);

            // ============================================================
            // ASSERT
            // ============================================================

            _documentMetadataRepository.Verify(
                x => x.CreateAsync(It.IsAny<DocumentMetadata>()),
                Times.Once);
        }

        // ============================================================
        // TEST: SAVES CHANGES
        // ============================================================

        [Fact]
        public async Task Process_WithValidFile_SavesChanges()
        {
            // ============================================================
            // ARRANGE
            // ============================================================

            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // File validation
            // ------------------------------------------------------------

            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // PDF extraction
            // ------------------------------------------------------------

            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Returns(new DocumentExtractionResult
                {
                    FileName = "test.pdf",
                    PageCount = 1,
                    ExtractedText = "Invoice No 12345",
                    ProcessedAt = DateTime.UtcNow
                });

            // ------------------------------------------------------------
            // Metadata extraction
            // ------------------------------------------------------------

            _documentMetadataService
                .Setup(x => x.ExtractMetadata(It.IsAny<string>()))
                .Returns(new DocumentMetadataDto
                {
                    DocumentType = "Invoice",
                    WordCount = 3,
                    CharacterCount = 18,
                    EstimatedReadingTimeMinutes = 1,
                    InvoiceNumber = "12345"
                });

            // ------------------------------------------------------------
            // AI analysis
            // ------------------------------------------------------------

            SetupSuccessfulAnalysis();

            // ------------------------------------------------------------
            // Document repository
            // ------------------------------------------------------------

            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            // ------------------------------------------------------------
            // Metadata repository
            // ------------------------------------------------------------

            _documentMetadataRepository
                .Setup(x => x.CreateAsync(It.IsAny<DocumentMetadata>()))
                .ReturnsAsync((DocumentMetadata metadata) => metadata);

            // ------------------------------------------------------------
            // SaveChangesAsync()
            // ------------------------------------------------------------

            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // ============================================================
            // ACT
            // ============================================================

            await _service.Process(dto);

            // ============================================================
            // ASSERT
            // ============================================================

            _documentRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }
    }
}