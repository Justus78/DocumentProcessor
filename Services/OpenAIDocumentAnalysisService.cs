using DocumentProcessor.Dtos;
using DocumentProcessor.Interfaces;
using OpenAI.Chat;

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
        public async Task<DocumentAnalysisResult> AnalyzeAsync(
            string extractedText)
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

                    Return the information as structured JSON.
                    Do not invent information that is not present
                    in the document.
                    """),

                new UserChatMessage(extractedText)
            };

            ChatCompletion completion = await _chatClient.CompleteChatAsync(
                messages);

            var response = completion.Content[0].Text;

            // We'll replace this with proper structured output
            // parsing in the next step.
            return new DocumentAnalysisResult
            {
                Summary = response
            };
        } // end analyze async
    } // end class
} // end namespace