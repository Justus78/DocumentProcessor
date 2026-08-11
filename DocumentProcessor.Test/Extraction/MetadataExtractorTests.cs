using DocumentProcessor.Extraction;
using Xunit;

namespace DocumentProcessor.Tests.Extraction
{
    public class MetadataExtractorTests
    {
        // ============================================================
        // DetectDocumentType
        // ============================================================

        [Fact]
        public void DetectDocumentType_WithInvoiceText_ReturnsInvoice()
        {
            // Arrange
            var text = "This is an invoice for services.";

            // Act
            var result = MetadataExtractor.DetectDocumentType(text);

            // Assert
            Assert.Equal("Invoice", result);
        }

        [Fact]
        public void DetectDocumentType_WithResumeText_ReturnsResume()
        {
            // Arrange
            var text = "John Smith Resume Software Developer";

            // Act
            var result = MetadataExtractor.DetectDocumentType(text);

            // Assert
            Assert.Equal("Resume", result);
        }

        [Fact]
        public void DetectDocumentType_WithContractText_ReturnsContract()
        {
            // Arrange
            var text = "This contract is between two parties.";

            // Act
            var result = MetadataExtractor.DetectDocumentType(text);

            // Assert
            Assert.Equal("Contract", result);
        }

        [Fact]
        public void DetectDocumentType_WithUnknownText_ReturnsUnknown()
        {
            // Arrange
            var text = "This is a random document.";

            // Act
            var result = MetadataExtractor.DetectDocumentType(text);

            // Assert
            Assert.Equal("Unknown", result);
        }

        [Fact]
        public void DetectDocumentType_IsCaseInsensitive()
        {
            // Arrange
            var text = "THIS IS AN INVOICE";

            // Act
            var result = MetadataExtractor.DetectDocumentType(text);

            // Assert
            Assert.Equal("Invoice", result);
        }


        // ============================================================
        // CountWords
        // ============================================================

        [Fact]
        public void CountWords_WithNormalText_ReturnsCorrectCount()
        {
            // Arrange
            var text = "This document contains five words";

            // Act
            var result = MetadataExtractor.CountWords(text);

            // Assert
            Assert.Equal(5, result);
        }

        [Fact]
        public void CountWords_WithEmptyText_ReturnsZero()
        {
            // Arrange
            var text = "";

            // Act
            var result = MetadataExtractor.CountWords(text);

            // Assert
            Assert.Equal(0, result);
        }


        // ============================================================
        // CalculateReadingTime
        // ============================================================

        [Fact]
        public void CalculateReadingTime_WithLessThan200Words_ReturnsOne()
        {
            // Arrange
            var wordCount = 100;

            // Act
            var result = MetadataExtractor.CalculateReadingTime(wordCount);

            // Assert
            Assert.Equal(1, result);
        }

        [Fact]
        public void CalculateReadingTime_With400Words_ReturnsTwo()
        {
            // Arrange
            var wordCount = 400;

            // Act
            var result = MetadataExtractor.CalculateReadingTime(wordCount);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void CalculateReadingTime_WithZeroWords_ReturnsOne()
        {
            // Arrange
            var wordCount = 0;

            // Act
            var result = MetadataExtractor.CalculateReadingTime(wordCount);

            // Assert
            Assert.Equal(1, result);
        }


        // ============================================================
        // ExtractDate
        // ============================================================

        [Fact]
        public void ExtractDate_WithValidDate_ReturnsDate()
        {
            // Arrange
            var text = "Invoice Date 8/3/2026";

            // Act
            var result = MetadataExtractor.ExtractDate(text);

            // Assert
            Assert.Equal("8/3/2026", result);
        }

        [Fact]
        public void ExtractDate_WithNoDate_ReturnsNull()
        {
            // Arrange
            var text = "This document contains no date.";

            // Act
            var result = MetadataExtractor.ExtractDate(text);

            // Assert
            Assert.Null(result);
        }


        // ============================================================
        // ExtractInvoiceTotal
        // ============================================================

        [Fact]
        public void ExtractInvoiceTotal_WithValidInvoice_ReturnsTotal()
        {
            // Arrange
            var text = """
                Subtotal $1200
                Sales Tax $100
                Total $1300
                """;

            // Act
            var result = MetadataExtractor.ExtractInvoiceTotal(text);

            // Assert
            Assert.Equal(1300m, result);
        }

        [Fact]
        public void ExtractInvoiceTotal_DoesNotReturnSubtotal()
        {
            // Arrange
            var text = """
                Subtotal $1200
                Sales Tax $100
                Total $1300
                """;

            // Act
            var result = MetadataExtractor.ExtractInvoiceTotal(text);

            // Assert
            Assert.NotEqual(1200m, result);
            Assert.Equal(1300m, result);
        }

        [Fact]
        public void ExtractInvoiceTotal_WithNoInvoiceTotal_ReturnsNull()
        {
            // Arrange
            var text = "Subtotal $1200 Sales Tax $100";

            // Act
            var result = MetadataExtractor.ExtractInvoiceTotal(text);

            // Assert
            Assert.Null(result);
        }


        // ============================================================
        // ExtractInvoiceNumber
        // ============================================================

        [Fact]
        public void ExtractInvoiceNumber_WithInvoiceNumber_ReturnsNumber()
        {
            // Arrange
            var text = "Invoice No 12345";

            // Act
            var result = MetadataExtractor.ExtractInvoiceNumber(text);

            // Assert
            Assert.Equal("12345", result);
        }

        [Fact]
        public void ExtractInvoiceNumber_WithNoInvoiceNumber_ReturnsNull()
        {
            // Arrange
            var text = "This invoice does not contain a number.";

            // Act
            var result = MetadataExtractor.ExtractInvoiceNumber(text);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void ExtractInvoiceNumber_WithNoInvoiceWord_ReturnsNull()
        {
            // Arrange
            var text = "This document does not contain the search word.";

            // Act
            var result = MetadataExtractor.ExtractInvoiceNumber(text);

            // Assert
            Assert.Null(result);
        }
    }
}