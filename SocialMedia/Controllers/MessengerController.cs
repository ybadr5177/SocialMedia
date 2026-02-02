using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Service.MetaService;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessengerController : ControllerBase
    {
        private readonly MessengerService _service;

        public MessengerController(MessengerService service)
        {
            _service = service;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send(string recipientId, string message, [FromHeader] string pageToken)
        {
            return Ok(await _service.SendMessageAsync(pageToken, recipientId, message));
        }

        [HttpPost("send-image")]
        public async Task<IActionResult> SendImage([FromQuery] string recipientId, [FromQuery] string imageUrl, [FromHeader] string pageToken)
        {
            return Ok(await _service.SendImageAsync(pageToken, recipientId, imageUrl));
        }

        // إضافة send-file أو send-template هنا لو محتاج أنواع رسائل إضافية
    }
}
