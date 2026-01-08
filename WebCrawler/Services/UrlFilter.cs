namespace WebCrawler.Services
{
    /// <summary>
    /// Defines URL filtering and normalization logic used
    /// to determine which URLs should be crawled.
    /// </summary>
    public interface IUrlFilter
    {
        /// <summary>
        /// Determines whether the specified URL should be crawled
        /// based on filtering rules and the base URL context.
        /// </summary>
        /// <param name="url">The URL to evaluate.</param>
        /// <param name="baseUrl">The base URL from which the link was discovered.</param>
        /// <returns>
        /// <c>true</c> if the URL should be crawled; otherwise, <c>false</c>.
        /// </returns>
        bool ShouldCrawl(string url, string baseUrl);

        /// <summary>
        /// Normalizes a URL by resolving it against a base URL and
        /// removing fragments and query components.
        /// </summary>
        /// <param name="url">The URL to normalize.</param>
        /// <param name="baseUrl">The base URL used to resolve relative URLs.</param>
        /// <returns>The normalized absolute URL.</returns>
        string NormalizeUrl(string url, string baseUrl);
    }

    /// <summary>
    /// Provides a default implementation of <see cref="IUrlFilter"/>
    /// that applies domain restrictions, extension exclusions,
    /// and URL normalization rules.
    /// </summary>
    public class UrlFilter : IUrlFilter
    {
        private readonly List<string> _excludedExtensions = new()
        {
            ".pdf", ".jpg", ".jpeg", ".png", ".gif", ".zip", ".exe",
            ".mp4", ".mp3", ".avi", ".doc", ".docx", ".xls", ".xlsx"
        };

        /// <summary>
        /// Determines whether a URL should be crawled based on
        /// domain matching, scheme validation, and file type exclusions.
        /// </summary>
        /// <param name="url">The URL to evaluate.</param>
        /// <param name="baseUrl">The base URL from which the link was discovered.</param>
        /// <returns>
        /// <c>true</c> if the URL passes all filters; otherwise, <c>false</c>.
        /// </returns>
        public bool ShouldCrawl(string url, string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;

            try
            {
                var uri = new Uri(url);
                var baseUri = new Uri(baseUrl);

                // Ensure the URL belongs to the same domain
                if (uri.Host != baseUri.Host) return false;

                // Exclude URLs with unwanted file extensions
                if (_excludedExtensions.Any(ext =>
                    uri.AbsolutePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
                    return false;

                // Exclude mailto links and URLs with fragments
                if (uri.Scheme == "mailto" || uri.Fragment.Length > 0) return false;

                return true;
            }
            catch
            {
                // Invalid URL format
                return false;
            }
        }

        /// <summary>
        /// Normalizes a URL by resolving relative paths against the base URL
        /// and returning a canonical absolute path without fragments.
        /// </summary>
        /// <param name="url">The URL to normalize.</param>
        /// <param name="baseUrl">The base URL used to resolve relative URLs.</param>
        /// <returns>The normalized URL, or the original URL if normalization fails.</returns>
        public string NormalizeUrl(string url, string baseUrl)
        {
            try
            {
                var uri = new Uri(new Uri(baseUrl), url);
                return uri.GetLeftPart(UriPartial.Path);
            }
            catch
            {
                // Fallback to original URL if normalization fails
                return url;
            }
        }
    }
}
