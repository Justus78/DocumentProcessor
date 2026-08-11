using DocumentProcessor.Models;
using DocumentProcessor.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Xunit;

namespace DocumentProcessor.Test.Services
{
    public class FileValidationServiceTests
    {
        // ============================================================
        // SERVICE UNDER TEST
        // ============================================================
        //
        // This is the REAL FileValidationService.
        //
        // We are testing its actual validation logic.
        //
        // The only dependency it has is IOptions<DocumentProcessingOptions>.
        // We will provide that configuration ourselves in the constructor.
        // ============================================================

        private readonly FileValidationService _service;


        // ============================================================
        // TEST CONFIGURATION
        // ============================================================
        //
        // These values represent the configuration our application
        // would normally get from appsettings.json.
        //
        // For our tests:
        //
        //     AllowedExtensions = .pdf
        //     MaxFileSizeMB = 5
        //
        // This means:
        //
        //     test.pdf       -> allowed
        //     test.txt       -> rejected
        //     4 MB PDF       -> allowed
        //     6 MB PDF       -> rejected
        // ============================================================

        private readonly DocumentProcessingOptions _options =
            new DocumentProcessingOptions
            {
                AllowedExtensions = new List<string> { ".pdf" },
                MaxFileSizeMB = 5
            };


        // ============================================================
        // TEST CONSTRUCTOR
        // ============================================================
        //
        // FileValidationService expects:
        //
        //     IOptions<DocumentProcessingOptions>
        //
        // We don't need a real configuration system for a unit test.
        //
        // Options.Create() wraps our configuration object in the
        // IOptions<T> interface that the service expects.
        // ============================================================

        public FileValidationServiceTests()
        {
            var options = Options.Create(_options);

            _service = new FileValidationService(options);
        }


        // ============================================================
        // TEST 1: NULL FILE
        // ============================================================
        //
        // If no file was supplied at all, the service should reject it.
        // ============================================================

        [Fact]
        public void Validate_WithNullFile_ReturnsInvalid()
        {
            // ========================================================
            // Arrange
            // ========================================================
            //
            // We deliberately pass null because we want to test the
            // first validation rule.
            // ========================================================

            IFormFile? file = null;


            // ========================================================
            // Act
            // ========================================================

            var result = _service.Validate(file!);


            // ========================================================
            // Assert
            // ========================================================

            Assert.False(result.IsValid);

            Assert.Equal(
                "No file was uploaded.",
                result.ErrorMessage);
        }


        // ============================================================
        // TEST 2: EMPTY FILE
        // ============================================================
        //
        // A file can exist but contain zero bytes.
        //
        // The service should reject that file.
        // ============================================================

        [Fact]
        public void Validate_WithEmptyFile_ReturnsInvalid()
        {
            // Arrange

            using var stream = new MemoryStream();

            var file = new FormFile(
                stream,
                0,
                0,
                "file",
                "test.pdf");


            // Act

            var result = _service.Validate(file);


            // Assert

            Assert.False(result.IsValid);

            Assert.Equal(
                "The uploaded file is empty.",
                result.ErrorMessage);
        }


        // ============================================================
        // TEST 3: INVALID FILE EXTENSION
        // ============================================================
        //
        // Our configuration only allows .pdf files.
        //
        // Therefore a .txt file should be rejected.
        // ============================================================

        [Fact]
        public void Validate_WithUnsupportedExtension_ReturnsInvalid()
        {
            // Arrange

            var content = new byte[] { 1, 2, 3 };

            using var stream = new MemoryStream(content);

            var file = new FormFile(
                stream,
                0,
                content.Length,
                "file",
                "test.txt");


            // Act

            var result = _service.Validate(file);


            // Assert

            Assert.False(result.IsValid);

            Assert.Equal(
                "File type .txt is not supported.",
                result.ErrorMessage);
        }


        // ============================================================
        // TEST 4: VALID PDF
        // ============================================================
        //
        // This is the basic happy-path test.
        //
        // The file:
        //
        //     - exists
        //     - contains data
        //     - has an allowed extension
        //     - is below the size limit
        //
        // Therefore validation should succeed.
        // ============================================================

        [Fact]
        public void Validate_WithValidPdf_ReturnsValid()
        {
            // Arrange

            var content = new byte[] { 1, 2, 3 };

            using var stream = new MemoryStream(content);

            var file = new FormFile(
                stream,
                0,
                content.Length,
                "file",
                "test.pdf");


            // Act

            var result = _service.Validate(file);


            // Assert

            Assert.True(result.IsValid);

            Assert.Empty(result.ErrorMessage);
        }


        // ============================================================
        // TEST 5: FILE TOO LARGE
        // ============================================================
        //
        // Our test configuration allows files up to 5 MB.
        //
        // We'll create a fake file that reports a size larger than
        // 5 MB.
        //
        // We don't actually need to allocate 6 MB of memory just to
        // test the size check.
        //
        // FormFile allows us to specify the length separately.
        // ============================================================

        [Fact]
        public void Validate_WithFileTooLarge_ReturnsInvalid()
        {
            // Arrange

            const long fileSize =
                (5L * 1024 * 1024) + 1;

            using var stream = new MemoryStream();

            var file = new FormFile(
                stream,
                0,
                fileSize,
                "file",
                "test.pdf");


            // Act

            var result = _service.Validate(file);


            // Assert

            Assert.False(result.IsValid);

            Assert.Equal(
                "File exceeds 5MB limit.",
                result.ErrorMessage);
        }


        // ============================================================
        // TEST 6: FILE EXACTLY AT SIZE LIMIT
        // ============================================================
        //
        // This is an important boundary test.
        //
        // Our code says:
        //
        //     if (file.Length > maxBytes)
        //
        // Notice the ">".
        //
        // Therefore a file exactly equal to 5 MB should still be
        // accepted.
        // ============================================================

        [Fact]
        public void Validate_WithFileExactlyAtSizeLimit_ReturnsValid()
        {
            // Arrange

            const long fileSize =
                5L * 1024 * 1024;

            using var stream = new MemoryStream();

            var file = new FormFile(
                stream,
                0,
                fileSize,
                "file",
                "test.pdf");


            // Act

            var result = _service.Validate(file);


            // Assert

            Assert.True(result.IsValid);

            Assert.Empty(result.ErrorMessage);
        }


        // ============================================================
        // TEST 7: EXTENSION CHECK IS CASE-INSENSITIVE
        // ============================================================
        //
        // The service uses:
        //
        //     ToLowerInvariant()
        //
        // Therefore:
        //
        //     test.pdf
        //     test.PDF
        //     test.Pdf
        //
        // should all be treated as .pdf.
        //
        // This test verifies that behavior.
        // ============================================================

        [Fact]
        public void Validate_WithUppercasePdfExtension_ReturnsValid()
        {
            // Arrange

            var content = new byte[] { 1, 2, 3 };

            using var stream = new MemoryStream(content);

            var file = new FormFile(
                stream,
                0,
                content.Length,
                "file",
                "test.PDF");


            // Act

            var result = _service.Validate(file);


            // Assert

            Assert.True(result.IsValid);

            Assert.Empty(result.ErrorMessage);
        }
    }
}