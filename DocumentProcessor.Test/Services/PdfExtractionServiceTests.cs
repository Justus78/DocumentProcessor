using DocumentProcessor.Models;
using DocumentProcessor.Services;
using System.Text;
using UglyToad.PdfPig.Core;
using Xunit;

namespace DocumentProcessor.Test.Services
{
    public class PdfExtractionServiceTests
    {
        // ============================================================
        // SERVICE UNDER TEST
        // ============================================================
        //
        // Unlike our DocumentProcessingService tests, we don't need
        // Moq here.
        //
        // PdfExtractionService has no dependencies injected into its
        // constructor.
        //
        // We are therefore testing a real instance of the service.
        // ============================================================

        private readonly PdfExtractionService _service;

        public PdfExtractionServiceTests()
        {
            _service = new PdfExtractionService();
        }


        // ============================================================
        // TEST: VALID PDF EXTRACTS TEXT
        // ============================================================

        [Fact]
        public void Extract_WithValidPdf_ExtractsText()
        {
            // ========================================================
            // Arrange
            // ========================================================
            //
            // Use one of our known-good sample PDFs.
            //
            // IMPORTANT:
            // Change this filename if your sample PDF has a different
            // name.
            // ========================================================

            var pdfPath = Path.Combine(
                AppContext.BaseDirectory,
                "SampleDocuments",
                "test1.pdf");

            using var stream = File.OpenRead(pdfPath);

            var documentId = Guid.NewGuid();

            // ========================================================
            // Act
            // ========================================================

            var result = _service.Extract(
                stream,
                "test1.pdf",
                documentId,
                100);


            // ========================================================
            // Assert
            // ========================================================

            Assert.NotNull(result);

            // We expect the PDF to contain some extracted text.
            Assert.False(string.IsNullOrWhiteSpace(result.ExtractedText));
        }


        // ============================================================
        // TEST: VALID PDF RETURNS PAGE COUNT
        // ============================================================

        [Fact]
        public void Extract_WithValidPdf_ReturnsPageCount()
        {
            // Arrange

            var pdfPath = Path.Combine(
                AppContext.BaseDirectory,
                "SampleDocuments",
                "test1.pdf");

            using var stream = File.OpenRead(pdfPath);

            var documentId = Guid.NewGuid();

            // Act

            var result = _service.Extract(
                stream,
                "test1.pdf",
                documentId,
                100);

            // Assert

            // A valid PDF should have at least one page.
            Assert.True(result.PageCount > 0);
        }


        // ============================================================
        // TEST: DOCUMENT ID IS PRESERVED
        // ============================================================

        [Fact]
        public void Extract_WithValidPdf_PreservesDocumentId()
        {
            // Arrange

            var pdfPath = Path.Combine(
                AppContext.BaseDirectory,
                "SampleDocuments",
                "test1.pdf");

            using var stream = File.OpenRead(pdfPath);

            var documentId = Guid.NewGuid();

            // Act

            var result = _service.Extract(
                stream,
                "test1.pdf",
                documentId,
                100);

            // Assert

            Assert.Equal(documentId, result.DocumentId);
        }


        // ============================================================
        // TEST: FILE NAME IS PRESERVED
        // ============================================================

        [Fact]
        public void Extract_WithValidPdf_PreservesFileName()
        {
            // Arrange

            var pdfPath = Path.Combine(
                AppContext.BaseDirectory,
                "SampleDocuments",
                "test1.pdf");

            using var stream = File.OpenRead(pdfPath);

            var documentId = Guid.NewGuid();

            // Act

            var result = _service.Extract(
                stream,
                "test1.pdf",
                documentId,
                100);

            // Assert

            Assert.Equal("test1.pdf", result.FileName);
        }


        // ============================================================
        // TEST: PROCESSING TIME IS PRESERVED
        // ============================================================

        [Fact]
        public void Extract_WithValidPdf_PreservesProcessingTime()
        {
            // Arrange

            var pdfPath = Path.Combine(
                AppContext.BaseDirectory,
                "SampleDocuments",
                "test1.pdf");

            using var stream = File.OpenRead(pdfPath);

            var documentId = Guid.NewGuid();

            var processingTimeMs = 123;


            // Act

            var result = _service.Extract(
                stream,
                "test1.pdf",
                documentId,
                processingTimeMs);


            // Assert

            Assert.Equal(
                processingTimeMs,
                result.ProcessingTimeMs);
        }


        // ============================================================
        // TEST: INVALID PDF
        // ============================================================

        [Fact]
        public void Extract_WithInvalidPdf_ThrowsPdfDocumentFormatException()
        {
            // ========================================================
            // Arrange
            // ========================================================
            //
            // This is deliberately NOT a real PDF.
            //
            // PdfPig should reject this stream when it attempts to
            // open it.
            // ========================================================

            var invalidPdfContent =
                "This is definitely not a PDF file.";

            using var stream = new MemoryStream(
                Encoding.UTF8.GetBytes(invalidPdfContent));

            var documentId = Guid.NewGuid();


            // ========================================================
            // Act + Assert
            // ========================================================
            //
            // We expect PdfPig to throw when it tries to open the
            // invalid document.
            //
            // We're intentionally using Exception here rather than
            // PdfDocumentFormatException for the moment.
            //
            // Once we confirm exactly what PdfPig throws in our
            // version, we can make this assertion more specific.
            // ========================================================

            var exception = Assert.Throws<PdfDocumentFormatException>(() =>
                _service.Extract(
                    stream,
                    "invalid.pdf",
                    documentId,
                    100));

            // ========================================================
            // Assert
            // ========================================================
            //
            // Verify that PdfPig reported the expected reason for
            // rejecting the document.
            // ========================================================

            Assert.Contains(
                "Could not find the version header comment",
                exception.Message);
        } // end test
    } // end class
} // end namespace