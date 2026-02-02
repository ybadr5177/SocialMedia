using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.DTO.Meta;
using SocialMedia.Service.MetaService;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacebookController : ControllerBase
    {
        private readonly FacebookPageService _service;

        public FacebookController(FacebookPageService service)
        {
            _service = service;
        }

        [HttpGet("pages")]
        public async Task<IActionResult> GetPages([FromQuery] string token)
        {
            return Ok(await _service.GetPagesAsync(token));
        }

        [HttpGet("posts")]
        public async Task<IActionResult> GetPosts([FromQuery] string pageId, [FromQuery] string pageToken, [FromQuery] string after = null)
        {
            return Ok(await _service.GetPostsWithPagingAsync(pageId, pageToken, after));
        }

        [HttpPost("post")]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostDto dto, [FromHeader] string pageToken)
        {
            return Ok(await _service.CreatePostAsync(dto.PageId, pageToken, dto.Message));
        }

        [HttpPut("post")]
        public async Task<IActionResult> EditPost([FromBody] EditPostDto dto, [FromHeader] string pageToken)
        {
            return Ok(await _service.EditPostAsync(dto.PostId, pageToken, dto.Message));
        }

        [HttpDelete("post/{postId}")]
        public async Task<IActionResult> DeletePost(string postId, [FromHeader] string pageToken)
        {
            return Ok(await _service.DeletePostAsync(postId, pageToken));
        }

        [HttpGet("comments")]
        public async Task<IActionResult> GetComments([FromQuery] string postId, [FromHeader] string pageToken)
        {
            return Ok(await _service.GetCommentsAsync(postId, pageToken));
        }

        [HttpPost("comments/reply")]
        public async Task<IActionResult> ReplyToComment([FromBody] ReplyCommentDto dto, [FromHeader] string pageToken)
        {
            return Ok(await _service.ReplyToCommentAsync(dto.CommentId, dto.Message, pageToken));
        }
    }
}
