using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebCrawler.Models;
using WebCrawler.Services;

namespace WebCrawler.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrawlerController : ControllerBase
    {
        private readonly IWebCrawlerService _crawlerService;

        public CrawlerController(IWebCrawlerService crawlerService)
        {
            _crawlerService = crawlerService;
        }

        [HttpPost("crawl")]
        public async Task<ActionResult<CrawlJob>> Crawl(
            [FromBody] CrawlRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.StartUrl))
            {
                return BadRequest("StartUrl is required");
            }

            if (!Uri.TryCreate(request.StartUrl, UriKind.Absolute, out _))
            {
                return BadRequest("Invalid URL format");
            }

            try
            {
                var result = await _crawlerService.CrawlAsync(request, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
