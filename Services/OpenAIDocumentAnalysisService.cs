using DocumentProcessor.Dtos;
using DocumentProcessor.Interfaces;
using OpenAI.Chat;
using System.Text.Json;

namespace DocumentProcessor.Services
{
    /// <summary>
    /// Provides AI-powered analysis of extracted document text.
    /// </summary>
    public class OpenAIDocumentAnalysisService : IDocumentAnalysisService
    {
        private readonly ChatClient _chatClient;

        public OpenAIDocumentAnalysisService(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        /// <summary>
        /// Analyzes extracted document text using an AI model.
        /// </summary>
        /// <param name="extractedText">
        /// The text extracted from the document.
        /// </param>
        /// <returns>
        /// A structured result containing the AI-generated analysis.
        /// </returns>
        public async Task<DocumentAnalysisResult> AnalyzeAsync(string extractedText)
        {
            if (string.IsNullOrWhiteSpace(extractedText))
            {
                throw new ArgumentException(
                    "Extracted text cannot be empty.",
                    nameof(extractedText));
            }

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(
                    """
                    You are a document analysis assistant.

                    Analyze the provided document text and identify:
                    - The document type
                    - A concise summary
                    - Invoice number, if present
                    - Invoice date, if present
                    - Vendor or sender
                    - Customer or recipient
                    - Total monetary amount, if present
                    - Important pieces of information

                    Return ONLY valid JSON matching this structure:

                    {
                        "documentType": "string",
                        "summary": "string",
                        "invoiceNumber": "string or null",
                        "invoiceDate": "YYYY-MM-DD or null",
                        "vendor": "string or null",
                        "customer": "string or null",
                        "total": "number or null",
                        "keyInformation": [
                            "string"
                        ]
                    }

                    Do not include markdown.
                    Do not include ```json.
                    Do not invent information that is not present
                    in the document.
                    """),

                new UserChatMessage(extractedText)
            };

            var result = await _chatClient.CompleteChatAsync(messages);

            var completion = result.Value;

            var response = completion.Content[0].Text;

            var analysis = JsonSerializer.Deserialize<DocumentAnalysisResult>(
                response,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (analysis == null)
            {
                throw new InvalidOperationException(
                    "AI returned an invalid document analysis response.");
            }

            return analysis;
        } // end analyze async
    } // end class
} // end namespace