namespace WebCrawler.Models
{
    /// <summary>
    /// Represents a request to initiate a web crawl with
    /// configurable extraction and traversal options.
    /// </summary>
    public class CrawlRequest
    {
        /// <summary>
        /// Gets or sets the starting URL for the crawl.
        /// </summary>
        public string StartUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the maximum depth the crawler is allowed
        /// to traverse from the starting URL.
        /// </summary>
        public int MaxDepth { get; set; } = 3;

        /// <summary>
        /// Gets or sets the maximum number of pages the crawler
        /// will process before stopping.
        /// </summary>
        public int MaxPages { get; set; } = 100;

        /// <summary>
        /// Gets or sets a value indicating whether hyperlinks
        /// should be extracted from crawled pages.
        /// </summary>
        public bool ExtractLinks { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether image URLs
        /// should be extracted from crawled pages.
        /// </summary>
        public bool ExtractImages { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether page metadata
        /// (e.g., title, description, keywords) should be extracted.
        /// </summary>
        public bool ExtractMetadata { get; set; } = true;
    }
}
