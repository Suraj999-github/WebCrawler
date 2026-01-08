namespace WebCrawler.Models
{
    /// <summary>
    /// Represents a single crawl job, including its configuration,
    /// execution status, and aggregated results.
    /// </summary>
    public class CrawlJob
    {
        /// <summary>
        /// Gets or sets the unique identifier for the crawl job.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the starting URL from which the crawl begins.
        /// </summary>
        public string StartUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time when the crawl job started.
        /// </summary>
        public DateTime StartedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the crawl job completed.
        /// Null if the job has not finished yet.
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Gets or sets the current status of the crawl job.
        /// </summary>
        public CrawlStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the total number of pages discovered during the crawl.
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// Gets or sets the number of pages that were successfully crawled.
        /// </summary>
        public int SuccessfulPages { get; set; }

        /// <summary>
        /// Gets or sets the number of pages that failed to crawl.
        /// </summary>
        public int FailedPages { get; set; }

        /// <summary>
        /// Gets or sets the collection of individual crawl results.
        /// </summary>
        public List<CrawlResult> Results { get; set; } = new();
    }

    /// <summary>
    /// Defines the possible states of a crawl job during its lifecycle.
    /// </summary>
    public enum CrawlStatus
    {
        /// <summary>
        /// The crawl job has been created but has not started yet.
        /// </summary>
        Queued,

        /// <summary>
        /// The crawl job is currently running.
        /// </summary>
        InProgress,

        /// <summary>
        /// The crawl job completed successfully.
        /// </summary>
        Completed,

        /// <summary>
        /// The crawl job terminated due to an error.
        /// </summary>
        Failed,

        /// <summary>
        /// The crawl job was cancelled before completion.
        /// </summary>
        Cancelled
    }
}
