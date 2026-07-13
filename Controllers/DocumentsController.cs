using DocumentProcessor.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentProcessor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IPdfExtractionService _pdfService;

        public DocumentsController(IPdfExtractionService pdfService)
        {
            _pdfService = pdfService;
        }

        [HttpPost("extract")]
        public IActionResult Extract(IFormFile file)
        {
            // check for empty file
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a PDF.");

            // make sure the file is a pdf
            if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
            {
                return BadRequest("Only PDF files are allowed.");
            }

            using var stream = file.OpenReadStream();

            var result = _pdfService.Extract(stream, file.FileName);

            return Ok(result);
        }
    }
}
