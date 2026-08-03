using System.Text.RegularExpressions;

namespace DocumentProcessor.Extraction
{ 
    public static class MetadataExtractor
    {

        public static string DetectDocumentType(string text)
        {
            if (text.Contains("invoice", StringComparison.OrdinalIgnoreCase))
                return "Invoice";

            if (text.Contains("resume", StringComparison.OrdinalIgnoreCase))
                return "Resume";

            if (text.Contains("contract", StringComparison.OrdinalIgnoreCase))
                return "Contract";

            return "Unknown";
        }


        public static int CountWords(string text)
        {
            return text
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Length;
        }


        public static int CalculateReadingTime(int wordCount)
        {
            return Math.Max(1, wordCount / 200);
        }


        public static string? ExtractDate(string text)
        {
            var match = Regex.Match(
                text,
                @"\b\d{1,2}/\d{1,2}/\d{2,4}\b");

            return match.Success
                ? match.Value
                : null;
        }


        public static decimal? ExtractInvoiceTotal(string text)
        {
            // Normalize all whitespace into single spaces.
            text = Regex.Replace(text, @"\s+", " ");

            // Look specifically for the invoice footer.
            var match = Regex.Match(
                text,
                @"Subtotal\s+\$?\d+(?:\.\d{2})?\s+Sales\s+Tax\s+\$?\d+(?:\.\d{2})?\s+Total\s+\$?(\d+(?:\.\d{2})?)",
                RegexOptions.IgnoreCase);

            if (!match.Success)
                return null;

            return decimal.TryParse(
                match.Groups[1].Value,
                out decimal amount)
                ? amount
                : null;
        }

        public static string? ExtractInvoiceNumber(string text)
        {
            var match = Regex.Match(
                text,
                @"Invoice\s*(?:No|#)?\s*:?\s*([A-Za-z0-9\-]+)",
                RegexOptions.IgnoreCase);

            return match.Success
                ? match.Groups[1].Value
                : null;
        }
    }
}
