namespace WebCrawler.Configuration
{
    /// <summary>
    /// Represents configuration settings used to control the behavior
    /// and limits of the web crawler.
    /// </summary>
    public class CrawlerSettings
    {
        /// <summary>
        /// Gets or sets the maximum depth the crawler will traverse
        /// starting from the initial URL.
        /// </summary>
        public int MaxDepth { get; set; } = 3;

        /// <summary>
        /// Gets or sets the maximum number of concurrent HTTP requests
        /// the crawler is allowed to execute.
        /// </summary>
        public int MaxConcurrentRequests { get; set; } = 5;

        /// <summary>
        /// Gets or sets the delay, in milliseconds, between consecutive
        /// HTTP requests to avoid overwhelming target servers.
        /// </summary>
        public int RequestDelayMs { get; set; } = 1000;

        /// <summary>
        /// Gets or sets the timeout duration, in seconds, for HTTP requests
        /// before they are aborted.
        /// </summary>
        public int TimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// Gets or sets the User-Agent string sent with each HTTP request
        /// to identify the crawler.
        /// </summary>
        public string UserAgent { get; set; } = "CustomWebCrawler/1.0";

        /// <summary>
        /// Gets or sets a value indicating whether the crawler should
        /// respect and follow rules defined in robots.txt files.
        /// </summary>
        public bool FollowRobotsTxt { get; set; } = true;

        /// <summary>
        /// Gets or sets the list of domains that the crawler is allowed
        /// to visit. If empty, all domains are allowed.
        /// </summary>
        public List<string> AllowedDomains { get; set; } = new();

        /// <summary>
        /// Gets or sets a list of URL patterns that should be excluded
        /// from crawling (e.g., file extensions or path fragments).
        /// </summary>
        public List<string> ExcludedPatterns { get; set; } = new();
    }
}
