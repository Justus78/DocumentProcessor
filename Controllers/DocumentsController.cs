using DocumentProcessor.Data.Repositories;
using DocumentProcessor.Interfaces;
using DocumentProcessor.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using DocumentProcessor.Dtos;
using static DocumentProcessor.Dtos.DocumentDtos;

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
        public async Task<IActionResult> GetAllDocuments()
        {
            var documents = await _documentProcessingService.GetAllDocumentsAsync(); 

            return Ok(documents);
        }


        [HttpPost("extract")]
        public async Task<IActionResult> Extract(DocumentSubmittedDto dto)
        {
            var result = await _documentProcessingService.Process(dto);

            return Ok(result);

        } // end post extract


    } // end controller
} // end namespace
