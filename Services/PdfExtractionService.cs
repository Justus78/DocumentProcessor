using DocumentProcessor.Interfaces;
using DocumentProcessor.Models;
using UglyToad.PdfPig;

namespace DocumentProcessor.Services
{
    public class PdfExtractionService : IPdfExtractionService
    {
        public DocumentExtractionResult Extract(Stream pdfStream, string fileName)
        {
            using var document = PdfDocument.Open(pdfStream);

            var text = "";

            foreach (var page in document.GetPages())
            {
                text += page.Text;
                text += Environment.NewLine;
            }

            return new DocumentExtractionResult
            {
                FileName = fileName,
                PageCount = document.NumberOfPages,
                ExtractedText = text
            };
        }
    }
}
