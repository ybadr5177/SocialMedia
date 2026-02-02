using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Interface;
using SocialMedia.Service;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstagramRSSController : ControllerBase
    {
        private readonly InstagramServiceRSS _rssService;

        public InstagramRSSController(InstagramServiceRSS rssService)
        {
            _rssService = rssService;
        }
        [HttpGet("rss")]
        public async Task<IActionResult> GetRss()
        {
            var rssUrl = "https://rss.app/feeds/v1.1/1Z6Hdyaw9LEwUQGE.json";
            var data = await _rssService.GetRssAsync(rssUrl);

            return Ok(data);
        }

      
    }
}
