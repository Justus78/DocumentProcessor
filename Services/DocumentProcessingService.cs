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
        private readonly ILogger<DocumentProcessingService> _logger;
        private readonly IDocumentRepository _documentRepository;
        private readonly IDocumentMetadataService _documentMetadataService;
        private readonly IDocumentMetadataRepository _documentMetadataRepository;
        private readonly IDocumentAnalysisService _documentAnalysisService;
        private IPdfExtractionService object1;
        private IFileValidationService object2;
        private ILogger<DocumentProcessingService> object3;
        private IDocumentRepository object4;
        private IDocumentMetadataService object5;
        private IDocumentMetadataRepository object6;

        public DocumentProcessingService(
            IPdfExtractionService pdfService,
            IFileValidationService fileValidator,
            ILogger<DocumentProcessingService> logger,
            IDocumentRepository repository,
            IDocumentMetadataService documentMetadataService,
            IDocumentMetadataRepository documentMetadataRepository,
            IDocumentAnalysisService documentAnalysisService)
        {
            _pdfService = pdfService;
            _fileValidator = fileValidator;
            _logger = logger;
            _documentRepository = repository;
            _documentMetadataService = documentMetadataService;
            _documentMetadataRepository = documentMetadataRepository;
            _documentAnalysisService = documentAnalysisService;
        }

        public DocumentProcessingService(IPdfExtractionService object1, IFileValidationService object2, ILogger<DocumentProcessingService> object3, IDocumentRepository object4, IDocumentMetadataService object5, IDocumentMetadataRepository object6)
        {
            this.object1 = object1;
            this.object2 = object2;
            this.object3 = object3;
            this.object4 = object4;
            this.object5 = object5;
            this.object6 = object6;
        }

        public async Task<DocumentExtractionResult> Process(DocumentSubmittedDto dto)
        {
            // ============================================================
            // Validation
            // ============================================================

            var validation = _fileValidator.Validate(dto.File);

            if (!validation.IsValid)
            {
                _logger.LogWarning(
                    "Document upload failed validation. DocumentId: {DocumentId}. Reason: {Reason}",
                    dto.DocumentId,
                    validation.ErrorMessage);

                throw new DocumentValidationException(validation.ErrorMessage);
            }

            _logger.LogInformation(
                "Starting document extraction. DocumentId: {DocumentId}, FileName: {FileName}, Size: {Size}",
                dto.DocumentId,
                dto.File.FileName,
                dto.File.Length);

            // ============================================================
            // Create Initial Document
            // ============================================================

            var document = DocumentMapper.CreateDocument(dto);

            await _documentRepository.CreateAsync(document);

            try
            {
                // ========================================================
                // PDF Extraction
                // ========================================================

                var stopwatch = Stopwatch.StartNew();

                using var stream = dto.File.OpenReadStream();

                var result = _pdfService.Extract(
                    stream,
                    dto.File.FileName,
                    dto.DocumentId,
                    stopwatch.ElapsedMilliseconds);

                stopwatch.Stop();

                var processingTime = stopwatch.ElapsedMilliseconds;

                // ========================================================
                // AI Document Analysis
                // ========================================================

                var analysis = await _documentAnalysisService
                    .AnalyzeAsync(result.ExtractedText);

                // ========================================================
                // Update Document
                // ========================================================



                DocumentMapper.UpdateAfterProcessing(document, result, processingTime);

                // ========================================================
                // Extract Metadata
                // ========================================================

                var metadataDto = _documentMetadataService.ExtractMetadata(result.ExtractedText);

                metadataDto.DocumentId = document.Id;

                // ========================================================
                // Persist Metadata
                // ========================================================

                var metadata = DocumentMetadataMapper.ToEntity(metadataDto);

                await _documentMetadataRepository.CreateAsync(metadata);

                // ========================================================
                // Save Changes
                // ========================================================

                await _documentRepository.SaveChangesAsync();

                // ========================================================
                // Build Response
                // ========================================================

                result.DocumentId = document.Id;
                result.ProcessedAt = document.ProcessedAt;
                result.ProcessingTimeMs = processingTime;
                result.Metadata = metadataDto;

                _logger.LogInformation(
                    "Document extraction completed. DocumentId: {DocumentId}, Pages: {PageCount}, ProcessingTimeMs: {Elapsed}",
                    document.Id,
                    result.PageCount,
                    processingTime);

                return result;
            }
            catch (Exception ex)
            {
                // ========================================================
                // Handle Processing Failure
                // ========================================================

                DocumentMapper.UpdateAfterFailure(document, ex);

                await _documentRepository.SaveChangesAsync();

                _logger.LogError(
                    ex,
                    "Document processing failed. DocumentId: {DocumentId}",
                    document.Id);

                throw;
            }
        }

        public async Task<PagedResultDto<DocumentSummaryDto>> GetAllDocumentsAsync(
            DocumentQueryDto query)
        {
            var result = await _documentRepository
                .GetDocumentsAsync(query);

            return new PagedResultDto<DocumentSummaryDto>
            {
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

            if (document is null)
            {
                return null;
            }

            return document.MapToDocumentDetail();
        }
    }
}