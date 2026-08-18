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
        //     
        //
        // When unit testing DocumentProcessingService, we DON'T want
        // to use the real implementations of these dependencies.
        //
        // For example, we don't want this test to:
        //
        //     - actually process a PDF
        //     - actually connect to a database
        //     - actually save metadata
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
        //
        // This is the REAL DocumentProcessingService.
        //
        // We are testing this class.
        //
        // The dependencies above are fake/mock objects that we give
        // to this real service.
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
        //
        // .Object gives us the actual mocked interface/object that
        // can be passed into the service constructor.
        //
        // For example:
        //
        //     _fileValidator
        //
        // is the Moq wrapper.
        //
        //     _fileValidator.Object
        //
        // is the fake IFileValidationService that our service uses.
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
        // TEST: INVALID FILE
        // ============================================================
        //
        // This test verifies that DocumentProcessingService correctly
        // handles a file that fails validation.
        //
        // Expected behavior:
        //
        //     1. The validator says the file is invalid.
        //     2. DocumentProcessingService throws
        //        DocumentValidationException.
        //     3. Processing stops at that point.
        //
        // We are NOT testing whether the validator itself correctly
        // identifies an invalid file.
        //
        // That is the validator's responsibility and should have
        // its own tests.
        //
        // We are testing what DocumentProcessingService does when
        // the validator tells it:
        //
        //     "This file is invalid."
        // ============================================================

        [Fact]
        public async Task Process_WithInvalidFile_ThrowsDocumentValidationException()
        {
            // ========================================================
            // ARRANGE
            // ========================================================
            //
            // Arrange is where we prepare everything the test needs.
            //
            // We create a fake uploaded file.
            //
            // The actual contents don't matter for this test because
            // our mocked validator is going to reject the file before
            // DocumentProcessingService ever tries to read it.
            // ========================================================

            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");


            // Create the DTO that would normally come from the
            // controller when a user uploads a document.
            //
            // In the real application:
            //
            //     HTTP request
            //          ↓
            //     DocumentsController
            //          ↓
            //     DocumentSubmittedDto
            //          ↓
            //     DocumentProcessingService
            //
            // Our unit test skips the HTTP/controller portion and
            // creates the DTO directly.

            var dto = new DocumentSubmittedDto
            {
                File = file
            };


            // ========================================================
            // CONFIGURE THE MOCK VALIDATOR
            // ========================================================
            //
            // This is one of the most important parts of Moq.
            //
            // We are telling our fake IFileValidationService:
            //
            // "Whenever Validate() is called with ANY IFormFile,
            // return this FileValidationResult."
            //
            // It.IsAny<IFormFile>() means we don't care which file
            // gets passed to Validate().
            //
            // .Returns(...) tells the mock what it should give back.
            //
            // So when our real service executes:
            //
            //     _fileValidator.Validate(dto.File)
            //
            // it will receive:
            //
            //     IsValid = false
            //     ErrorMessage = "Invalid PDF file."
            //
            // This lets us control the dependency's behavior without
            // running the real file-validation logic.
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
            //
            // Act is where we actually execute the code we're testing.
            //
            // We call the REAL DocumentProcessingService.
            //
            // We expect Process() to throw a
            // DocumentValidationException.
            //
            // Assert.ThrowsAsync<T>() is an xUnit method that:
            //
            //     1. Executes the code we provide.
            //     2. Waits for the async operation.
            //     3. Checks whether the expected exception was thrown.
            //
            // If DocumentValidationException is NOT thrown,
            // this test fails.
            //
            // The returned "exception" variable contains the actual
            // exception that was thrown, allowing us to inspect it.
            // ========================================================

            var exception = await Assert.ThrowsAsync<DocumentValidationException>(
                () => _service.Process(dto));


            // ========================================================
            // ASSERT
            // ========================================================
            //
            // Now we verify that the exception contains the error
            // message we expected.
            //
            // This verifies that the validation failure from our mock
            // was correctly passed into DocumentValidationException.
            // ========================================================

            Assert.Equal(
                "Invalid PDF file.",
                exception.Message);

            // verify that the document was never created in the document repository
            _documentRepository.Verify(
                x => x.CreateAsync(It.IsAny<Document>()),
                Times.Never);
        } // end test

        [Fact]
        public async Task Process_WithValidFile_ReturnsExtractionResult()
        {
            // ============================================================
            // Arrange
            // ============================================================

            // Create a fake file that represents the PDF the user uploaded.
            //
            // We don't need an actual PDF here because this is a UNIT TEST
            // of DocumentProcessingService.
            //
            // The PDF extraction service will be mocked. That means we can
            // tell it what result to return without actually opening or
            // processing a PDF.
            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            // Create the DTO that would normally come from the controller.
            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // Mock the file validator
            // ------------------------------------------------------------
            //
            // We want this test to follow the SUCCESSFUL path through
            // Process(), so the validator needs to report that the file
            // is valid.
            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Mock the PDF extraction service
            // ------------------------------------------------------------
            //
            // Pretend that the PDF extraction was successful.
            //
            // The real PdfExtractionService would open the PDF and extract
            // the text. We don't want to test that here. That is a separate
            // service with its own tests.
            //
            // Instead, we're telling our mock:
            //
            // "Whenever DocumentProcessingService asks you to extract a PDF,
            // return this result."
            var extractionResult = new DocumentExtractionResult
            {
                DocumentId = dto.DocumentId,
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
            //
            // Our real metadata service would examine the extracted text
            // and look for things such as:
            //
            // - Document type
            // - Invoice number
            // - Invoice total
            // - Word count
            // - Character count
            //
            // Again, we don't want to test that service here.
            // We're testing DocumentProcessingService, so we'll simply
            // tell the mock what metadata it should return.
            var metadataDto = new DocumentMetadataDto
            {
                DocumentId = dto.DocumentId,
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
            // Act
            // ------------------------------------------------------------
            //
            // Now we actually call the method we're testing.
            //
            // Everything that DocumentProcessingService depends on has
            // been replaced with our mocks.
            var result = await _service.Process(dto);

            // ------------------------------------------------------------
            // Assert
            // ------------------------------------------------------------
            //
            // First, make sure Process() actually returned a result.
            Assert.NotNull(result);

            // Make sure the result contains the information that came
            // from our mocked PDF extraction service.
            Assert.Equal("test.pdf", result.FileName);
            Assert.Equal(1, result.PageCount);
            Assert.Equal("Invoice No 12345", result.ExtractedText);

            // Make sure the metadata returned by the metadata service
            // made it all the way into the final result.
            Assert.NotNull(result.Metadata);
            Assert.Equal("Invoice", result.Metadata.DocumentType);
            Assert.Equal("12345", result.Metadata.InvoiceNumber);
        } // end test

        [Fact]
        public async Task Process_WhenPdfExtractionFails_UpdatesDocumentAsFailedAndRethrows()
        {
            // ============================================================
            // Arrange
            // ============================================================

            // Create a fake uploaded file.
            //
            // We don't need a real PDF because the PDF extraction service
            // is going to be mocked to throw an exception.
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
            //
            // The file must pass validation so that Process() continues
            // far enough to reach the PDF extraction step.
            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Configure the document repository
            // ------------------------------------------------------------
            //
            // Process() creates the initial Document before attempting
            // PDF extraction.
            //
            // We don't need to do anything when CreateAsync() is called.
            // We only need to allow the call to happen.
            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            // ------------------------------------------------------------
            // Configure the PDF extraction service
            // ------------------------------------------------------------
            //
            // This is the important part of the test.
            //
            // Instead of returning a successful extraction result, we
            // simulate something going wrong while processing the PDF.
            //
            // This should cause DocumentProcessingService to enter its
            // catch block.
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

            // Process() should rethrow the exception after handling the
            // failure internally.
            //
            // Assert.ThrowsAsync verifies that the exception makes it back
            // to the caller.
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.Process(dto));

            // ============================================================
            // Assert
            // ============================================================

            // Verify that the original exception was preserved.
            Assert.Equal("PDF extraction failed.", exception.Message);

            // Process() should save the document after marking it as failed.
            //
            // This verifies that the catch block actually persisted the
            // failed document state.
            _documentRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        } // end test

        [Fact]
        public async Task Process_WithValidFile_CreatesDocument()
        {
            // ============================================================
            // ARRANGE
            // ============================================================
            //
            // We need to get the service far enough into the Process()
            // method that it reaches:
            //
            //     _documentRepository.CreateAsync(document);
            //
            // Therefore, we need to configure the dependencies that
            // Process() uses before that point.
            // ============================================================

            // Create a fake uploaded file.
            //
            // We don't need a real PDF because the PDF extraction service
            // is mocked.
            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            // Create the DTO that would normally come from the controller.
            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // Make the file validator report SUCCESS.
            // ------------------------------------------------------------
            //
            // If validation failed, Process() would throw an exception
            // before creating the Document.
            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Mock the PDF extraction service.
            // ------------------------------------------------------------
            //
            // Process() continues past document creation and eventually
            // calls the PDF extraction service.
            //
            // We need to give it a result so the rest of the method can
            // complete successfully.
            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Returns(new DocumentExtractionResult
                {
                    DocumentId = dto.DocumentId,
                    FileName = "test.pdf",
                    PageCount = 1,
                    ExtractedText = "Test document",
                    ProcessedAt = DateTime.UtcNow
                });

            // ------------------------------------------------------------
            // Mock metadata extraction.
            // ------------------------------------------------------------
            //
            // Process() also extracts metadata after PDF extraction.
            //
            // We don't care about testing metadata extraction here.
            // We just need the dependency to return a valid result.
            _documentMetadataService
                .Setup(x => x.ExtractMetadata(It.IsAny<string>()))
                .Returns(new DocumentMetadataDto
                {
                    DocumentId = dto.DocumentId,
                    DocumentType = "Unknown",
                    WordCount = 2,
                    CharacterCount = 13,
                    EstimatedReadingTimeMinutes = 1
                });

            // ------------------------------------------------------------
            // Mock repository operations.
            // ------------------------------------------------------------
            //
            // CreateAsync() returns a Task<Document>, so we need to tell
            // Moq what Document it should return.
            //
            // The actual return value isn't the important part of this
            // particular test. We are mainly interested in verifying that
            // CreateAsync() was called.
            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            // SaveChangesAsync() is also called later in Process().
            //
            // We configure it so the test can successfully reach the
            // return statement.
            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);


            // ============================================================
            // ACT
            // ============================================================
            //
            // Execute the REAL DocumentProcessingService.
            //
            // All of its dependencies are mocked.
            await _service.Process(dto);


            // ============================================================
            // ASSERT
            // ============================================================
            //
            // Verify that DocumentProcessingService called the repository's
            // CreateAsync() method exactly ONE time.
            //
            // It.IsAny<Document>() means:
            //
            // "We don't care about the exact Document object for this
            // test. We only care that a Document was passed to CreateAsync."
            //
            // Times.Once means the method must have been called exactly
            // once.
            _documentRepository.Verify(
                x => x.CreateAsync(It.IsAny<Document>()),
                Times.Once);
        } // end test

        [Fact]
        public async Task Process_WithValidFile_CreatesDocumentMetadata()
        {
            // ============================================================
            // ARRANGE
            // ============================================================

            // Create a fake uploaded file.
            //
            // We don't need a real PDF because the PDF extraction service
            // is mocked.
            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            // Create the DTO that would normally come from the controller.
            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // Configure file validation
            // ------------------------------------------------------------
            //
            // We want processing to continue, so the validator must
            // report that the file is valid.
            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // Configure PDF extraction
            // ------------------------------------------------------------
            //
            // Pretend that the PDF extraction was successful and returned
            // some text.
            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Returns(new DocumentExtractionResult
                {
                    DocumentId = dto.DocumentId,
                    FileName = "test.pdf",
                    PageCount = 1,
                    ExtractedText = "Invoice No 12345",
                    ProcessedAt = DateTime.UtcNow
                });

            // ------------------------------------------------------------
            // Configure metadata extraction
            // ------------------------------------------------------------
            //
            // Pretend that our metadata service examined the extracted
            // text and found this information.
            var metadataDto = new DocumentMetadataDto
            {
                DocumentId = dto.DocumentId,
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
            // Configure document repository
            // ------------------------------------------------------------
            //
            // Process() creates the Document before it creates the
            // metadata, so we need CreateAsync() to succeed.
            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            // Process() calls SaveChangesAsync() at the end.
            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // ------------------------------------------------------------
            // Configure metadata repository
            // ------------------------------------------------------------
            //
            // We don't actually want to write anything to the database.
            //
            // We just want CreateAsync() to successfully accept the
            // metadata entity.
            _documentMetadataRepository
                .Setup(x => x.CreateAsync(It.IsAny<DocumentMetadata>()))
                .ReturnsAsync((DocumentMetadata metadata) => metadata);


            // ============================================================
            // ACT
            // ============================================================

            // Run the REAL DocumentProcessingService.
            //
            // All of its dependencies are mocked.
            await _service.Process(dto);


            // ============================================================
            // ASSERT
            // ============================================================

            // Verify that the metadata repository was called exactly once.
            //
            // This proves that DocumentProcessingService took the metadata
            // returned by IDocumentMetadataService and attempted to
            // persist it through IDocumentMetadataRepository.
            _documentMetadataRepository.Verify(
                x => x.CreateAsync(It.IsAny<DocumentMetadata>()),
                Times.Once);
        } // end test

        [Fact]
        public async Task Process_WithValidFile_SavesChanges()
        {
            // ============================================================
            // ARRANGE
            // ============================================================

            // Create a fake uploaded file.
            var file = new FormFile(
                new MemoryStream(),
                0,
                0,
                "file",
                "test.pdf");

            // Create the DTO that would normally come from the controller.
            var dto = new DocumentSubmittedDto
            {
                File = file
            };

            // ------------------------------------------------------------
            // File validation
            // ------------------------------------------------------------
            //
            // Allow processing to continue.
            _fileValidator
                .Setup(x => x.Validate(It.IsAny<IFormFile>()))
                .Returns(new FileValidationResult
                {
                    IsValid = true
                });

            // ------------------------------------------------------------
            // PDF extraction
            // ------------------------------------------------------------
            //
            // Pretend that the PDF was successfully processed.
            _pdfService
                .Setup(x => x.Extract(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<Guid>(),
                    It.IsAny<long>()))
                .Returns(new DocumentExtractionResult
                {
                    DocumentId = dto.DocumentId,
                    FileName = "test.pdf",
                    PageCount = 1,
                    ExtractedText = "Invoice No 12345",
                    ProcessedAt = DateTime.UtcNow
                });

            // ------------------------------------------------------------
            // Metadata extraction
            // ------------------------------------------------------------
            //
            // Pretend that metadata extraction was successful.
            _documentMetadataService
                .Setup(x => x.ExtractMetadata(It.IsAny<string>()))
                .Returns(new DocumentMetadataDto
                {
                    DocumentId = dto.DocumentId,
                    DocumentType = "Invoice",
                    WordCount = 3,
                    CharacterCount = 18,
                    EstimatedReadingTimeMinutes = 1,
                    InvoiceNumber = "12345"
                });

            // ------------------------------------------------------------
            // Document repository
            // ------------------------------------------------------------
            //
            // CreateAsync() must succeed so processing can continue.
            _documentRepository
                .Setup(x => x.CreateAsync(It.IsAny<Document>()))
                .ReturnsAsync((Document document) => document);

            // ------------------------------------------------------------
            // Metadata repository
            // ------------------------------------------------------------
            //
            // CreateAsync() must also succeed.
            _documentMetadataRepository
                .Setup(x => x.CreateAsync(It.IsAny<DocumentMetadata>()))
                .ReturnsAsync((DocumentMetadata metadata) => metadata);

            // ------------------------------------------------------------
            // SaveChangesAsync()
            // ------------------------------------------------------------
            //
            // Tell Moq that SaveChangesAsync() should complete successfully.
            _documentRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);


            // ============================================================
            // ACT
            // ============================================================

            // Run the real service.
            await _service.Process(dto);


            // ============================================================
            // ASSERT
            // ============================================================

            // Verify that SaveChangesAsync() was called exactly once.
            //
            // This proves that the service actually persisted its changes
            // after successfully processing the document and metadata.
            _documentRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        } // end test
    }
}