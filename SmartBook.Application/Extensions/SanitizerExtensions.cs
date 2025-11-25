using System.Text.RegularExpressions;
using System.Web;

namespace SmartBook.Application.Extensions
{
    public static class SanitizerExtensions
    {
        public static string Sanitize(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            
            var decoded = HttpUtility.HtmlDecode(input);

            
            string clean = Regex.Replace(decoded, "<.*?>", string.Empty);

           
            clean = Regex.Replace(clean, "(?i)script|onerror|onload|alert|eval|javascript", string.Empty);

            return clean.Trim();
        }
    }
}