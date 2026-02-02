using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.DTO.x;
using SocialMedia.Service;
using System.Text.Json;

namespace SocialMedia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class XController : ControllerBase
    {
        private readonly XService _xService;

        public XController(XService xService)
        {
            _xService = xService;
        }
        [HttpGet("callback")]
        public async Task<ActionResult> Callback(
      [FromQuery] string code,
      [FromQuery] string state)
        {
            // هنا X رجّعك بعد Login
            // code ده مؤقت
            return Ok(new
            {
                message = "X callback received",
                code,
                state
            });
        }
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var userId = await _xService.GetMyUserIdAsync();
            return Ok(new { userId });
        }
        [HttpGet]
        [Route("user/{username}")]
        public async Task<IActionResult> GetUser(string username)
        {
            try
            {
                // استدعاء الخدمة
                var rawData = await _xService.GetUserAsync(username);

                // لو حابب تحول الـ JSON إلى كائن
                var userData = System.Text.Json.JsonSerializer.Deserialize<UserResponse>(rawData);

                // مثال على معالجة البيانات قبل الإرجاع
                var result = new
                {
                    userData.Id,
                    userData.Name,
                    userData.Username,
                    // إضافة أي معالجة أخرى هنا
                };

                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"حدث خطأ أثناء جلب البيانات: {ex.Message}");
            }
        }

    // نموذج للـ Response من منصة X
   

        [HttpGet]
        [Route("api/x/mytweets")]
        public async Task<IActionResult> GetMyTweets()
        {
            var rawTweets = await _xService.GetMyTweetsAsync();
            var tweets = JsonSerializer.Deserialize<List<TweetResponse>>(rawTweets);

            return Ok(tweets);
        }

        [HttpGet]
        [Route("api/x/tweet/{id}/replies")]
        public async Task<IActionResult> GetTweetReplies(string id)
        {
            var rawReplies = await _xService.GetTweetRepliesAsync(id);
            var replies = JsonSerializer.Deserialize<List<ReplyResponse>>(rawReplies);

            return Ok(replies);
        }
        [HttpGet]
        [Route("api/x/me")]
        public async Task<IActionResult> GetMyData()
        {
            var rawData = await _xService.GetMyDataAsync();
            var myData = JsonSerializer.Deserialize<UserResponse>(rawData);
            return Ok(myData);
        }

        [HttpGet]
        [Route("api/x/user/{userId}/tweets")]
        public async Task<IActionResult> GetUserTweets(string userId)
        {
            var rawData = await _xService.GetUserTweetsAsync(userId);
            var tweets = JsonSerializer.Deserialize<List<TweetResponse>>(rawData);
            return Ok(tweets);
        }

        [HttpGet]
        [Route("api/x/user/{userId}/likes")]
        public async Task<IActionResult> GetUserLikes(string userId)
        {
            var rawData = await _xService.GetUserLikesAsync(userId);
            var likes = JsonSerializer.Deserialize<List<TweetResponse>>(rawData);
            return Ok(likes);
        }

        [HttpGet]
        [Route("api/x/user/{userId}/followers")]
        public async Task<IActionResult> GetUserFollowers(string userId)
        {
            var rawData = await _xService.GetUserFollowersAsync(userId);
            var followers = JsonSerializer.Deserialize<List<UserResponse>>(rawData);
            return Ok(followers);
        }

        [HttpGet]
        [Route("api/x/user/{userId}/following")]
        public async Task<IActionResult> GetUserFollowing(string userId)
        {
            var rawData = await _xService.GetUserFollowingAsync(userId);
            var following = JsonSerializer.Deserialize<List<UserResponse>>(rawData);
            return Ok(following);
        }

        [HttpGet]
        [Route("api/x/search")]
        public async Task<IActionResult> SearchTweets([FromQuery] string query)
        {
            var rawData = await _xService.SearchTweetsAsync(query);
            var tweets = JsonSerializer.Deserialize<List<TweetResponse>>(rawData);
            return Ok(tweets);
        }

        [HttpGet]
        [Route("api/x/user/{userId}/mentions")]
        public async Task<IActionResult> GetMentions(string userId)
        {
            var rawData = await _xService.GetMentionsAsync(userId);
            var mentions = JsonSerializer.Deserialize<List<TweetResponse>>(rawData);
            return Ok(mentions);
        }
    }
}
