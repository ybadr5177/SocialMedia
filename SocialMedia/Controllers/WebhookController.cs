using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Service.MetaService;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly WebhookService _service;
        private const string VERIFY_TOKEN = "YOUR_VERIFY_TOKEN";

        public WebhookController(WebhookService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Verify(string hub_mode, string hub_verify_token, string hub_challenge)
        {
            if (_service.Verify(hub_mode, hub_verify_token, hub_challenge, VERIFY_TOKEN))
                return Ok(hub_challenge);

            return Unauthorized();
        }

        [HttpPost]
        public async Task<IActionResult> Receive([FromBody] object payload)
        {
            await _service.HandleEventAsync(payload.ToString());
            return Ok();
        }
    }
}
