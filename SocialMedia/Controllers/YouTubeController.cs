using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Interface;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YouTubeController : ControllerBase
    {
        private readonly IYouTubeService _youTubeService;

        public YouTubeController(IYouTubeService youTubeService)
        {
            _youTubeService = youTubeService;
        }

        [HttpGet("videos")]
        public async Task<IActionResult> GetVideos()
        {
            var data = await _youTubeService.GetChannelVideosAsync();
            return Ok(data); // JSON جاهز
        }
    }
}
