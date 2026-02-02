using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.DTO.Meta;
using SocialMedia.Service.MetaService;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstagramController : ControllerBase
    {
        private readonly InstagramService _service;

        public InstagramController(InstagramService service)
        {
            _service = service;
        }

        [HttpGet("media")]
        public async Task<IActionResult> GetMedia([FromQuery] string igUserId, [FromHeader] string token, [FromQuery] string after = null)
        {
            return Ok(await _service.GetMediaWithPagingAsync(igUserId, token, after));
        }

        [HttpPost("post")]
        public async Task<IActionResult> CreatePost([FromBody] CreateInstagramPostDto dto, [FromHeader] string token)
        {
            var container = await _service.CreateMediaAsync(dto.IgUserId, dto.ImageUrl, dto.Caption, token);
            return Ok(container);
        }

        [HttpPost("publish")]
        public async Task<IActionResult> PublishMedia([FromBody] PublishInstagramMediaDto dto, [FromHeader] string token)
        {
            return Ok(await _service.PublishMediaAsync(dto.IgUserId, dto.CreationId, token));
        }

        [HttpDelete("media/{mediaId}")]
        public async Task<IActionResult> DeleteMedia(string mediaId, [FromHeader] string token)
        {
            return Ok(await _service.DeleteMediaAsync(mediaId, token));
        }
    }
}
