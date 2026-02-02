using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Helpers;
using SocialMedia.Service.MetaService;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MetaAuthService _authService;
        private readonly MetaTokenHelper _tokenHelper;

        public AuthController(MetaAuthService authService, MetaTokenHelper tokenHelper)
        {
            _authService = authService;
            _tokenHelper = tokenHelper;
        }

        [HttpGet("login")]
        public IActionResult Login([FromQuery] string redirectUri, [FromQuery] string state)
        {
            var url = _authService.GetLoginUrl(redirectUri, state);
            return Ok(new { url });
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string redirectUri)
        {
            var shortTokenResponse = await _authService.ExchangeCodeForTokenAsync(code, redirectUri);
            var longToken = await _tokenHelper.ExchangeLongLivedTokenAsync(shortTokenResponse.AccessToken);
            return Ok(new
            {
                AccessToken = longToken.access_token,
                ExpiresIn = longToken.expires_in
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] string accessToken)
        {
            var newToken = await _tokenHelper.RefreshTokenIfNeededAsync(accessToken);
            return Ok(new { AccessToken = newToken });
        }
    }
}
