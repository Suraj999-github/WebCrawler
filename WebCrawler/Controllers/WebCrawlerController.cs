using Microsoft.AspNetCore.Mvc;
using WebCrawler.Models;
using WebCrawler.Services;

namespace WebCrawler.Controllers
{
    public class WebCrawlerController : Controller
    {
        private readonly IWebCrawlerService _crawlerService;

        public WebCrawlerController(IWebCrawlerService crawlerService)
        {
            _crawlerService = crawlerService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Crawl([FromBody] CrawlRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.StartUrl))
            {
                return BadRequest(new { error = "StartUrl is required" });
            }

            if (!Uri.TryCreate(request.StartUrl, UriKind.Absolute, out _))
            {
                return BadRequest(new { error = "Invalid URL format" });
            }

            try
            {
                var result = await _crawlerService.CrawlAsync(request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
