using DocumentProcessor.Data.Repositories;
using DocumentProcessor.Interfaces;
using DocumentProcessor.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using DocumentProcessor.Dtos;
using static DocumentProcessor.Dtos.DocumentDtos;
using DocumentProcessor.Dtos.Requests;

namespace DocumentProcessor.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentProcessingService _documentProcessingService;

        public DocumentsController(IDocumentProcessingService documentProcessingService)
        {
            _documentProcessingService = documentProcessingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDocuments([FromQuery] DocumentQueryDto query)
        {
            var documents = await _documentProcessingService
                .GetAllDocumentsAsync(query);

            return Ok(documents);
        }

        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetDocumentByIdAsync([FromRoute] Guid id)
        {
            var document = await _documentProcessingService.GetDocumentDetails(id);

            return Ok(document);
        }


        [HttpPost("extract")]
        public async Task<IActionResult> Extract(DocumentSubmittedDto dto)
        {
            var result = await _documentProcessingService.Process(dto);

            return Ok(result);

        } // end post extract

    } // end controller
} // end namespace
