using DocumentProcessor.Interfaces;
using DocumentProcessor.Models;
using Microsoft.Extensions.Options;

namespace DocumentProcessor.Services
{
    public class FileValidationService : IFileValidationService
    {
        private readonly DocumentProcessingOptions _options;


        /// <summary>
        /// Constructor injection gives us access to our configuration settings.
        /// </summary>
        public FileValidationService(
            IOptions<DocumentProcessingOptions> options)
        {
            _options = options.Value;
        }

        /// <summary>
        /// Checks:
        /// - File exists
        /// - File has content
        /// - Extension is allowed
        /// - File size is acceptable
        /// </summary>
        public FileValidationResult Validate(IFormFile file)
        {
            if (file == null)
            {
                return new FileValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "No file was uploaded."
                };
            }


            if (file.Length == 0)
            {
                return new FileValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "The uploaded file is empty."
                };
            }



            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_options.AllowedExtensions.Contains(extension))
            {
                return new FileValidationResult
                {
                    IsValid = false,
                    ErrorMessage =
                        $"File type {extension} is not supported."
                };
            }

            var maxBytes = _options.MaxFileSizeMB * 1024 * 1024;

            if (file.Length > maxBytes)
            {
                return new FileValidationResult
                {
                    IsValid = false,
                    ErrorMessage =
                        $"File exceeds {_options.MaxFileSizeMB}MB limit."
                };
            }

            return new FileValidationResult
            {
                IsValid = true
            };
        }
    }
}
