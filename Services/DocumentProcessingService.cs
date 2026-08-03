using DocumentProcessor.Controllers;
using DocumentProcessor.Dtos;
using DocumentProcessor.Dtos.Requests;
using DocumentProcessor.Dtos.Responses;
using DocumentProcessor.Infrastructure.Exceptions;
using DocumentProcessor.Interfaces;
using DocumentProcessor.Mappers;
using DocumentProcessor.Models;
using System.Diagnostics;
using static DocumentProcessor.Dtos.DocumentDtos;

namespace DocumentProcessor.Services
{
    public class DocumentProcessingService : IDocumentProcessingService
    {
        private readonly IPdfExtractionService _pdfService;
        private readonly IFileValidationService _fileValidator;
        private readonly ILogger<DocumentsController> _logger;
        private readonly IDocumentRepository _documentRepository;
        private readonly IDocumentMetadataService _documentMetadataService;

        public DocumentProcessingService(
            IPdfExtractionService pdfService, 
            IFileValidationService fileValidator,
            ILogger<DocumentsController> logger, 
            IDocumentRepository repository,
            IDocumentMetadataService documentMetadataService)
        {
            _pdfService = pdfService;
            _fileValidator = fileValidator;
            _logger = logger;
            _documentRepository = repository;
            _documentMetadataService = documentMetadataService;
        }

        public async Task<DocumentExtractionResult> Process(DocumentDtos.DocumentSubmittedDto dto)
        {
            // Validate the uploaded file before processing.
            var validation = _fileValidator.Validate(dto.File);

            if (!validation.IsValid)
            {
                // log the warning with logger
                _logger.LogWarning(
                    "Document upload failed validation. DocumentId: {DocumentId}. Reason: {Reason}",
                    dto.DocumentId,
                    validation.ErrorMessage);

                // throw exception from middleware
                throw new DocumentValidationException(validation.ErrorMessage);
            }

            // log start before document extraction
            _logger.LogInformation(
                "Starting document extraction. DocumentId: {DocumentId}, FileName: {FileName}, Size: {Size}",
                dto.DocumentId,
                dto.File.FileName,
                dto.File.Length);

            // create the initial db entry for the document
            var document = new Document
            {
                Id = dto.DocumentId,
                FileName = dto.File.FileName,
                UploadedAt = DateTime.UtcNow,
                Status = DocumentStatus.Processing,                
            };

            // add the document
            await _documentRepository.CreateAsync(document);

            try 
            {
                // start extracting the document
                var stopwatch = Stopwatch.StartNew();

                using var stream = dto.File.OpenReadStream();

                var result = _pdfService.Extract(
                    stream,
                    dto.File.FileName,
                    dto.DocumentId,
                    stopwatch.ElapsedMilliseconds
                 );

                stopwatch.Stop();

                // update the tracked entity
                document.Status = DocumentStatus.Completed;
                document.ExtractedText = result.ExtractedText;
                document.PageCount = result.PageCount;
                document.ProcessedAt = DateTime.UtcNow;
                document.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;

                // test metadata extraction
                var metadata = _documentMetadataService.ExtractMetadata(result.ExtractedText);

                // save the changes
                await _documentRepository.SaveChangesAsync();
                result.DocumentId = dto.DocumentId;
                result.ProcessedAt = DateTime.UtcNow;
                result.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;
                result.Metadata = metadata;

                _logger.LogInformation(
                    "Document extraction completed. DocumentId: {DocumentId}, Pages: {PageCount}, ProcessingTimeMs: {Elapsed}",
                    dto.DocumentId,
                    result.PageCount,
                    stopwatch.ElapsedMilliseconds);

                return result;
            } 

            catch (Exception ex)
            {
                document.Status = DocumentStatus.Failed;
                document.ErrorMesssage = ex.Message;

                await _documentRepository.SaveChangesAsync();

                _logger.LogError(
                    ex,
                    "Document processing failed. DocumentId: {DocumentId}",
                    document.Id);

                throw;
            } // end try catch
        } // end process task

        public async Task<PagedResultDto<DocumentSummaryDto>> GetAllDocumentsAsync(DocumentQueryDto query)
        {

            var result = await _documentRepository
                .GetDocumentsAsync(query);

            // return the paginated dtos
            return new PagedResultDto<DocumentSummaryDto>
            {
                // adds the mapped document objects to the paginated dto
                Items = result.Documents
                    .Select(DocumentMapper.MapToDocumentSummary)
                    .ToList(),

                Page = query.Page,

                PageSize = query.PageSize,

                TotalCount = result.TotalCount
            };
        }

        public async Task<DocumentDetailDto?> GetDocumentDetails(Guid id)
        {
            var document = await _documentRepository.GetByIdAsync(id);

            if (document == null) { return null; } 

            return document.MapToDocumentDetail();
        } // end get by id
    } // end service
} // end namespace
