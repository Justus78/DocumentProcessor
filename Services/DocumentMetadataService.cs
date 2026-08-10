using DocumentProcessor.Dtos;
using DocumentProcessor.Extraction;
using DocumentProcessor.Interfaces;

namespace DocumentProcessor.Services
{
    public class DocumentMetadataService : IDocumentMetadataService
    {
        public DocumentMetadataDto ExtractMetadata(string text)
        {
            var metadata = new DocumentMetadataDto();

            if (string.IsNullOrWhiteSpace(text))
            {
                return metadata;
            }

            metadata.DocumentType =
                MetadataExtractor.DetectDocumentType(text);

            metadata.WordCount =
                MetadataExtractor.CountWords(text);

            metadata.CharacterCount =
                text.Length;

            metadata.EstimatedReadingTimeMinutes =
                MetadataExtractor.CalculateReadingTime(
                    metadata.WordCount);

            metadata.DateFound =
                MetadataExtractor.ExtractDate(text);

            metadata.InvoiceTotal =
                MetadataExtractor.ExtractInvoiceTotal(text);

            metadata.InvoiceNumber =
                MetadataExtractor.ExtractInvoiceNumber(text);

            return metadata;
        }
    }
}