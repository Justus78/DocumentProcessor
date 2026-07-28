namespace DocumentProcessor.Infrastructure.Exceptions
{
    public class DocumentValidationException : Exception
    {
        public DocumentValidationException(string message)
            : base(message)
        {
        }
    }
}
