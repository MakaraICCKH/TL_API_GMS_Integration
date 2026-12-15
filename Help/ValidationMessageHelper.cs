namespace CoreWebAPI.Help
{
    public static class ValidationMessageHelper
    {
        /// <summary>
        /// Converts raw .NET validation errors into friendly messages.
        /// </summary>
        public static string GetFriendlyErrorMessage(string originalError, string fieldName)
        {
            // Handle DateTime Conversion Error
            if (originalError.Contains("could not be converted to System.DateTime"))
            {
                return $"{fieldName} has an invalid date format.";
            }

            if (originalError.Contains("Int32"))
                return $"{fieldName} must be a number";

            if (originalError.Contains("Decimal"))
                return $"{fieldName} must be a valid decimal number";

            // Handle JSON Conversion / Type Errors
            if (originalError.Contains("The JSON value could not be converted"))
            {
                return $"{fieldName} contains an invalid value.";
            }

            // Default (fallback)
            return originalError;
        }

        /// <summary>
        /// Cleans field names like "$[0].receiptDate" → "receiptDate"
        /// "</summary>
        public static string NormalizeFieldName(string field)
        {
            if (field.StartsWith("$"))
            {
                // remove anything before last dot
                var index = field.LastIndexOf('.') + 1;
                return field.Substring(index);
            }

            if (string.IsNullOrEmpty(field))
                return field;

            // Check if field contains a dot — means it has index prefix
            if (field.Contains('.'))
            {
                var index = field.IndexOf('.') + 1;
                return field.Substring(index); // return text after the dot
            }

            return field;
        }
    }
}
