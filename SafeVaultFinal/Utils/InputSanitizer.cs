using System.Text.RegularExpressions;
using System.Net;

namespace SafeVaultFinal.Utils
{
    public static class InputSanitizer
    {
        private static readonly Regex ControlChars = new Regex(@"[\u0000-\u001F\u007F]+");

        private static readonly Regex ScriptTag = new Regex(@"<script.*?>.*?</script>", RegexOptions.Singleline | RegexOptions.IgnoreCase);

        public static string Sanitize(string input)
        {
            if (input == null) return null;

            string clean = ControlChars.Replace(input, "");
            clean = ScriptTag.Replace(clean, "");
            clean = clean.Replace("'", "").Replace("\"", "").Replace("--", "").Replace(";", "");

            return clean.Trim();
        }

        public static string EncodeForHtml(string input)
        {
            return WebUtility.HtmlEncode(input);
        }
    }
}
