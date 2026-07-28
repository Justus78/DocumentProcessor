namespace DocumentProcessor.Models
{
    /// <summary>
    /// Represents the current processing state of a document.
    /// EF Core will store these values as integers by default.
    /// </summary>
    public enum DocumentStatus
    {
        Uploaded = 0,
        Processing = 1,
        Completed = 2,
        Failed = 3
    }

}
