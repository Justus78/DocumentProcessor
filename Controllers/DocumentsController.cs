using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Controllers
{
    /// <summary>
    /// Provides endpoints for uploading, processing, and retrieving documents.
    /// </summary>
    [ApiController]
    [Route("api/documents")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentProcessingService _documentProcessingService;
        private readonly IDocumentAnalysisService _documentAnalysisService;

        public DocumentsController(IDocumentProcessingService documentProcessingService, IDocumentAnalysisService documentAnalysisService)
        {
            _documentProcessingService = documentProcessingService;
            _documentAnalysisService = documentAnalysisService;
        }

        /// <summary>
        /// Retrieves a paginated list of documents.
        /// </summary>
        /// <param name="query">
        /// Filtering, sorting, and pagination parameters.
        /// </param>
        /// <returns>
        /// A paginated collection of documents matching the specified criteria.
        /// </returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDocuments(
            [FromQuery] DocumentQueryDto query)
        {
            var documents = await _documentProcessingService
                .GetAllDocumentsAsync(query);

            return Ok(documents);
        }


        /// <summary>
        /// Retrieves a document by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the document.</param>
        /// <returns>The requested document and its metadata.</returns>
        [HttpGet("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDocumentByIdAsync(
            [FromRoute] Guid id)
        {
            var document = await _documentProcessingService
                .GetDocumentDetails(id);

            return Ok(document);
        }


        /// <summary>
        /// Uploads and processes a document.
        /// </summary>
        /// <param name="dto">
        /// The document file submitted for processing.
        /// </param>
        /// <returns>
        /// The result of document extraction and metadata processing.
        /// </returns>
        [HttpPost("extract")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Extract([FromForm] DocumentSubmittedDto dto)
        {
            var result = await _documentProcessingService.Process(dto);

            return Ok(result);
        } // end extract

        [HttpGet("test-ai")]
        public async Task<IActionResult> TestAi()
        {
            var result = await _documentAnalysisService.AnalyzeAsync(
                """
        Invoice #12345
        Vendor: Acme Office Supplies
        Customer: John Smith
        Invoice Date: August 17, 2026
        Total: $249.99

        Items:
        - Printer paper: $49.99
        - Ink cartridges: $200.00
        """);

            return Ok(result);
        }
    } // end controller
} // end namespace