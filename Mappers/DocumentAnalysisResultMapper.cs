using DocumentProcessor.Dtos;
using DocumentProcessor.Models;
using System.Reflection.Metadata.Ecma335;

namespace DocumentProcessor.Mappers
{
    public static class DocumentAnalysisResultMapper
    {
        public static DocumentAnalysisResult MapToAnalysisResult(this DocumentAnalysis analysis)
        {
            return new DocumentAnalysisResult
            {
                DocumentType = analysis.DocumentType ?? "Unknown",
                Summary = analysis.Summary,
                InvoiceNumber = analysis.InvoiceNumber,
                InvoiceDate = analysis.InvoiceDate,
                Vendor = analysis.Vendor,
                Customer = analysis.Customer,
                Total = analysis.Total,
                KeyInformation = analysis.KeyInformation,

            };
        }
    }
}
