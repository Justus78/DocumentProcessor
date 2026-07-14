using DocumentProcessor.Models;

namespace DocumentProcessor.Interfaces
{
    public interface IFileValidationService
    {
        /// <summary>
        /// Validates whether a file can be processed.
        /// </summary>
        FileValidationResult Validate(IFormFile file);
    }
}
