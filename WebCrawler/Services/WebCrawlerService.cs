using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using WebCrawler.Configuration;
using WebCrawler.Models;
using HtmlAgilityPack;

namespace WebCrawler.Services
{
    /// <summary>
    /// Defines the contract for a web crawler service
    /// capable of executing crawl jobs asynchronously.
    /// </summary>
    public interface IWebCrawlerService
    {
        /// <summary>
        /// Executes a crawl operation based on the supplied request.
        /// </summary>
        /// <param name="request">The crawl request configuration.</param>
        /// <param name="cancellationToken">Token used to cancel the crawl operation.</param>
        /// <returns>A completed <see cref="CrawlJob"/> containing crawl results.</returns>
        Task<CrawlJob> CrawlAsync(CrawlRequest request, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Default implementation of <see cref="IWebCrawlerService"/> that performs
    /// concurrent, depth-limited web crawling with configurable extraction rules.
    /// </summary>
    public class WebCrawlerService : IWebCrawlerService
    {
        private readonly HttpClient _httpClient;
        private readonly ICrawlQueue _queue;
        private readonly IUrlFilter _urlFilter;
        private readonly IMemoryCache _cache;
        private readonly CrawlerSettings _settings;
        private readonly SemaphoreSlim _semaphore;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebCrawlerService"/> class.
        /// </summary>
        public WebCrawlerService(
            HttpClient httpClient,
            ICrawlQueue queue,
            IUrlFilter urlFilter,
            IMemoryCache cache,
            IOptions<CrawlerSettings> settings)
        {
            _httpClient = httpClient;
            _queue = queue;
            _urlFilter = urlFilter;
            _cache = cache;
            _settings = settings.Value;

            // Controls maximum concurrent HTTP requests
            _semaphore = new SemaphoreSlim(_settings.MaxConcurrentRequests);

            _httpClient.DefaultRequestHeaders.Add("User-Agent", _settings.UserAgent);
            _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
        }

        /// <summary>
        /// Executes a crawl job asynchronously using breadth-first traversal
        /// with concurrency limits and cancellation support.
        /// </summary>
        public async Task<CrawlJob> CrawlAsync(CrawlRequest request, CancellationToken cancellationToken = default)
        {
            var job = new CrawlJob
            {
                StartUrl = request.StartUrl,
                StartedAt = DateTime.UtcNow,
                Status = CrawlStatus.InProgress
            };

            _queue.Clear();
            _queue.Enqueue(request.StartUrl, 0);

            var tasks = new List<Task>();

            while (!_queue.IsEmpty()
                   && job.TotalPages < request.MaxPages
                   && !cancellationToken.IsCancellationRequested)
            {
                if (_queue.TryDequeue(out var item))
                {
                    await _semaphore.WaitAsync(cancellationToken);

                    var task = Task.Run(async () =>
                    {
                        try
                        {
                            var result = await CrawlPageAsync(
                                item.Url,
                                item.Depth,
                                request,
                                cancellationToken);

                            // Protect shared CrawlJob state
                            lock (job)
                            {
                                job.Results.Add(result);
                                job.TotalPages++;

                                if (result.Error == null)
                                    job.SuccessfulPages++;
                                else
                                    job.FailedPages++;
                            }

                            // Enqueue newly discovered links
                            if (item.Depth < request.MaxDepth && result.Links.Any())
                            {
                                foreach (var link in result.Links)
                                {
                                    if (_urlFilter.ShouldCrawl(link, request.StartUrl))
                                    {
                                        _queue.Enqueue(link, item.Depth + 1);
                                    }
                                }
                            }

                            // Politeness delay
                            await Task.Delay(_settings.RequestDelayMs, cancellationToken);
                        }
                        finally
                        {
                            _semaphore.Release();
                        }
                    }, cancellationToken);

                    tasks.Add(task);
                }
            }

            await Task.WhenAll(tasks);

            job.CompletedAt = DateTime.UtcNow;
            job.Status = cancellationToken.IsCancellationRequested
                ? CrawlStatus.Cancelled
                : CrawlStatus.Completed;

            return job;
        }

        /// <summary>
        /// Crawls a single page and extracts content based on request settings.
        /// </summary>
        private async Task<CrawlResult> CrawlPageAsync(
            string url,
            int depth,
            CrawlRequest request,
            CancellationToken cancellationToken)
        {
            var result = new CrawlResult
            {
                Url = url,
                Depth = depth,
                CrawledAt = DateTime.UtcNow
            };

            try
            {
                var response = await _httpClient.GetAsync(url, cancellationToken);

                result.StatusCode = (int)response.StatusCode;
                result.ContentType = response.Content.Headers.ContentType?.MediaType ?? "";
                result.ContentLength = response.Content.Headers.ContentLength ?? 0;

                if (!response.IsSuccessStatusCode)
                {
                    result.Error = $"HTTP {result.StatusCode}";
                    return result;
                }

                // Only process HTML content
                if (!result.ContentType.Contains("text/html", StringComparison.OrdinalIgnoreCase))
                {
                    return result;
                }

                var html = await response.Content.ReadAsStringAsync(cancellationToken);
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                // Extract page title
                result.Title = doc.DocumentNode
                    .SelectSingleNode("//title")?.InnerText?.Trim() ?? "";

                if (request.ExtractMetadata)
                {
                    result.Metadata = ExtractMetadata(doc);
                }

                if (request.ExtractLinks)
                {
                    result.Links = ExtractLinks(doc, url);
                }

                if (request.ExtractImages)
                {
                    result.Images = ExtractImages(doc, url);
                }
            }
            catch (Exception ex)
            {
                result.Error = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Extracts metadata name/value pairs from HTML meta tags.
        /// </summary>
        private Dictionary<string, string> ExtractMetadata(HtmlDocument doc)
        {
            var metadata = new Dictionary<string, string>();
            var metaTags = doc.DocumentNode.SelectNodes("//meta[@name or @property]");

            if (metaTags != null)
            {
                foreach (var tag in metaTags)
                {
                    var name = tag.GetAttributeValue("name", "")
                               ?? tag.GetAttributeValue("property", "");

                    var content = tag.GetAttributeValue("content", "");

                    if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(content))
                    {
                        metadata[name] = content;
                    }
                }
            }

            return metadata;
        }

        /// <summary>
        /// Extracts and normalizes all hyperlinks from an HTML document.
        /// </summary>
        private List<string> ExtractLinks(HtmlDocument doc, string baseUrl)
        {
            var links = new List<string>();
            var linkNodes = doc.DocumentNode.SelectNodes("//a[@href]");

            if (linkNodes != null)
            {
                foreach (var link in linkNodes)
                {
                    var href = link.GetAttributeValue("href", "");

                    if (!string.IsNullOrEmpty(href))
                    {
                        var normalizedUrl = _urlFilter.NormalizeUrl(href, baseUrl);

                        if (!string.IsNullOrEmpty(normalizedUrl))
                        {
                            links.Add(normalizedUrl);
                        }
                    }
                }
            }

            return links.Distinct().ToList();
        }

        /// <summary>
        /// Extracts and resolves image URLs from an HTML document.
        /// </summary>
        private List<string> ExtractImages(HtmlDocument doc, string baseUrl)
        {
            var images = new List<string>();
            var imgNodes = doc.DocumentNode.SelectNodes("//img[@src]");

            if (imgNodes != null)
            {
                foreach (var img in imgNodes)
                {
                    var src = img.GetAttributeValue("src", "");

                    if (!string.IsNullOrEmpty(src))
                    {
                        try
                        {
                            var imageUrl = new Uri(new Uri(baseUrl), src).ToString();
                            images.Add(imageUrl);
                        }
                        catch
                        {
                            // Ignore invalid image URLs
                        }
                    }
                }
            }

            return images.Distinct().ToList();
        }
    }
}
