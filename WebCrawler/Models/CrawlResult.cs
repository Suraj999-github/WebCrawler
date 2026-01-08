namespace WebCrawler.Models
{
    /// <summary>
    /// Represents the result of crawling a single web page,
    /// including extracted content, resources, and metadata.
    /// </summary>
    public class CrawlResult
    {
        /// <summary>
        /// Gets or sets the URL of the crawled page.
        /// </summary>
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the depth at which this page was discovered
        /// relative to the starting URL.
        /// </summary>
        public int Depth { get; set; }

        /// <summary>
        /// Gets or sets the HTTP status code returned by the request.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets the title of the crawled page, if available.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the MIME content type of the crawled page.
        /// </summary>
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the length of the response content, in bytes.
        /// </summary>
        public long ContentLength { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the page was crawled.
        /// </summary>
        public DateTime CrawledAt { get; set; }

        /// <summary>
        /// Gets or sets the collection of hyperlinks extracted
        /// from the crawled page.
        /// </summary>
        public List<string> Links { get; set; } = new();

        /// <summary>
        /// Gets or sets the collection of image URLs extracted
        /// from the crawled page.
        /// </summary>
        public List<string> Images { get; set; } = new();

        /// <summary>
        /// Gets or sets the collection of metadata key-value pairs
        /// extracted from the crawled page (e.g., meta tags).
        /// </summary>
        public Dictionary<string, string> Metadata { get; set; } = new();

        /// <summary>
        /// Gets or sets the error message, if the page failed to crawl.
        /// Null if the crawl was successful.
        /// </summary>
        public string? Error { get; set; }
    }
}
