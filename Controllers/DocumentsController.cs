using DocumentProcessor.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection.Metadata;

namespace DocumentProcessor.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentsController : ControllerBase
    {
        private readonly IPdfExtractionService _pdfService;
        private readonly IFileValidationService _fileValidator;
        private readonly ILogger<DocumentsController> _logger;

        public DocumentsController(IPdfExtractionService pdfService,
            IFileValidationService fileValidator, ILogger<DocumentsController> logger)
        {
            _pdfService = pdfService;
            _fileValidator = fileValidator;
            _logger = logger;
        }

        /// <summary>
        /// Uploads a PDF document and extracts the text.
        /// </summary>
        [HttpPost("extract")]
        public IActionResult Extract(IFormFile file)
        {
            var stopwatch = Stopwatch.StartNew();
            var documentId = Guid.NewGuid();


            // Validate the uploaded file before processing.
            var validation = _fileValidator.Validate(file);

            if (!validation.IsValid)
            {
                // log the warning with logger
                _logger.LogWarning(
                    "Document upload failed validation. DocumentId: {DocumentId}. Reason: {Reason}",
                    documentId,
                    validation.ErrorMessage);

                // return bad request with document id and error
                return BadRequest(new
                {
                    documentId,
                    error = validation.ErrorMessage
                });
            }

            // log start before document extraction
            _logger.LogInformation(
                "Starting document extraction. DocumentId: {DocumentId}, FileName: {FileName}, Size: {Size}",
                documentId,
                file.FileName,
                file.Length);

            using var stream = file.OpenReadStream();

            throw new Exception("This is a test exception.");

            var result = _pdfService.Extract(stream, file.FileName, documentId, stopwatch.ElapsedMilliseconds);

            stopwatch.Stop();

            result.DocumentId = documentId;
            result.ProcessedAt = DateTime.UtcNow;
            result.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;

            _logger.LogInformation(
                "Document extraction completed. DocumentId: {DocumentId}, Pages: {PageCount}, ProcessingTimeMs: {Elapsed}",
                documentId,
                result.PageCount,
                stopwatch.ElapsedMilliseconds);

            return Ok(result);

            //try {

            //    // Opens the uploaded file as a readable stream.
            //    using var stream = file.OpenReadStream();

            //    // Sends the PDF stream to our extraction service.
            //    // Pass metadata into the extraction result.
            //    var result = _pdfService.Extract(stream, file.FileName, documentId, stopwatch.ElapsedMilliseconds);

            //    // Stop the timer after extraction completes
            //    stopwatch.Stop();


            //    // Add processing metadata to the response
            //    result.DocumentId = documentId;
            //    result.ProcessedAt = DateTime.UtcNow;
            //    result.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;

            //    // log the success
            //    _logger.LogInformation(
            //        "Document extraction completed. DocumentId: {DocumentId}, Pages: {PageCount}, ProcessingTimeMs: {Elapsed}",
            //        documentId,
            //        result.PageCount,
            //        stopwatch.ElapsedMilliseconds);

            //    // Returns the extracted information as JSON.
            //    return Ok(result);
            //} catch (Exception ex) {

            //    stopwatch.Stop();

            //    // log the error
            //    _logger.LogError(
            //        ex,
            //        "Document processing failed. DocumentId: {DocumentId}, FileName: {FileName}",
            //        documentId,
            //        file.FileName);

            //    // return the error withour exposing unecessary information
            //    return BadRequest(new
            //    {
            //        documentId,
            //        error =
            //        "The PDF could not be processed."
            //    });
            //} // end try catch

        } // end post extract
    } // end controller
} // end namespace
