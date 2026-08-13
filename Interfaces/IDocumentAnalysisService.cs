using DocumentProcessor.Dtos;

namespace DocumentProcessor.Interfaces
{
    /// <summary>
    /// Provides AI-powered analysis of extracted document text.
    /// </summary>
    public interface IDocumentAnalysisService
    {
        /// <summary>
        /// Analyzes extracted document text and returns structured
        /// information about the document.
        /// </summary>
        /// <param name="extractedText">
        /// The text extracted from the document.
        /// </param>
        /// <returns>
        /// A structured result containing the AI-generated analysis.
        /// </returns>
        Task<DocumentAnalysisResult> AnalyzeAsync(string extractedText);
    }
}