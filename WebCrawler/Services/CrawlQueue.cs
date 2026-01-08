using System.Collections.Concurrent;

namespace WebCrawler.Services
{
    /// <summary>
    /// Defines a thread-safe queue used to manage URLs
    /// scheduled for crawling.
    /// </summary>
    public interface ICrawlQueue
    {
        /// <summary>
        /// Enqueues a URL for crawling at the specified depth.
        /// Duplicate URLs should be ignored.
        /// </summary>
        /// <param name="url">The URL to enqueue.</param>
        /// <param name="depth">The crawl depth associated with the URL.</param>
        void Enqueue(string url, int depth);

        /// <summary>
        /// Attempts to dequeue the next URL to be crawled.
        /// </summary>
        /// <param name="item">
        /// When this method returns, contains the dequeued URL and depth
        /// if the operation was successful.
        /// </param>
        /// <returns>
        /// <c>true</c> if an item was successfully dequeued; otherwise, <c>false</c>.
        /// </returns>
        bool TryDequeue(out (string Url, int Depth) item);

        /// <summary>
        /// Gets a value indicating whether the queue is empty.
        /// </summary>
        bool IsEmpty();

        /// <summary>
        /// Gets the number of items currently in the queue.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Clears all queued URLs and resets the visited URL cache.
        /// </summary>
        void Clear();
    }

    /// <summary>
    /// Provides a thread-safe implementation of <see cref="ICrawlQueue"/>
    /// using a concurrent queue and a visited URL tracker.
    /// </summary>
    public class CrawlQueue : ICrawlQueue
    {
        private readonly ConcurrentQueue<(string Url, int Depth)> _queue = new();
        private readonly HashSet<string> _visited = new();
        private readonly object _lock = new();

        /// <summary>
        /// Gets the number of items currently in the crawl queue.
        /// </summary>
        public int Count => _queue.Count;

        /// <summary>
        /// Enqueues a URL for crawling if it has not been visited yet.
        /// Thread-safe and prevents duplicate URLs.
        /// </summary>
        /// <param name="url">The URL to enqueue.</param>
        /// <param name="depth">The crawl depth associated with the URL.</param>
        public void Enqueue(string url, int depth)
        {
            lock (_lock)
            {
                if (!_visited.Contains(url))
                {
                    _visited.Add(url);
                    _queue.Enqueue((url, depth));
                }
            }
        }

        /// <summary>
        /// Attempts to dequeue the next URL and its depth from the queue.
        /// </summary>
        /// <param name="item">
        /// When this method returns, contains the dequeued URL and depth
        /// if the operation succeeded.
        /// </param>
        /// <returns>
        /// <c>true</c> if an item was successfully dequeued; otherwise, <c>false</c>.
        /// </returns>
        public bool TryDequeue(out (string Url, int Depth) item)
        {
            return _queue.TryDequeue(out item);
        }

        /// <summary>
        /// Gets a value indicating whether the crawl queue is empty.
        /// </summary>
        public bool IsEmpty() => _queue.IsEmpty;

        /// <summary>
        /// Clears all queued URLs and visited URL records.
        /// </summary>
        public void Clear()
        {
            lock (_lock)
            {
                _queue.Clear();
                _visited.Clear();
            }
        }
    }
}
