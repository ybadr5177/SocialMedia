using Microsoft.AspNetCore.Mvc;
using SocialMedia.DTO.x;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SocialMedia.Service
{
    public class XService
    {


        private readonly HttpClient _http;
        private readonly string _token;
        private readonly TwitterClient _userClient;

        public XService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _token = config["X:BearerToken"];
            _userClient = new TwitterClient(
            config["X:ConsumerKey"],
            config["X:ConsumerSecret"],
            config["X:AccessToken"],
            config["X:AccessSecret"]
        }

        /*********************************************************************************/
        /*                                                                               */
        /*                                   Injections                                  */
        /*                                                                               */
        /*********************************************************************************/
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetUserAsync                                      */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetUserAsync(string username)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"https://api.x.com/2/users/by/username/{username}"
            );

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
        // جلب كل التغريدات الخاصة بالحساب
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetMyTweetsAsync                                  */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetMyTweetsAsync()
        {
            //var request = new HttpRequestMessage(
            //    HttpMethod.Get,
            //    "https://api.x.com/2/users/me/tweets"
            //);
            //request.Headers.Authorization =
            //    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            //var response = await _http.SendAsync(request);
            //response.EnsureSuccessStatusCode();

            //return await response.Content.ReadAsStringAsync();
            var tweets = await _userClient.Timelines.GetUserTimelineAsync("me");
            return JsonSerializer.Serialize(tweets);
        }

        // جلب التعليقات الخاصة بتغريدة معينة
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetTweetRepliesAsync                              */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetTweetRepliesAsync(string tweetId)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"https://api.x.com/2/tweets/{tweetId}/replies"
            );
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
        // مثال لجلب الإعجابات
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetUserLikesAsync                                 */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetUserLikesAsync(string userId)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"https://api.x.com/2/users/{userId}/liked_tweets"
            );
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }

        // مثال للبحث في التغريدات الحديثة
        /*********************************************************************************/
        /*                                                                               */
        /*                             SearchTweetsAsync                                 */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> SearchTweetsAsync(string query)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"https://api.x.com/2/tweets/search/recent?query={Uri.EscapeDataString(query)}"
            );
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetMyDataAsync                                    */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetMyDataAsync()
        {
            //var request = new HttpRequestMessage(HttpMethod.Get, "https://api.x.com/2/users/me");
            //request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            //var response = await _http.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            //return await response.Content.ReadAsStringAsync();
            var user = await _userClient.Users.GetAuthenticatedUserAsync();
            return JsonSerializer.Serialize(user);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetUserTweetsAsync                                */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetUserTweetsAsync(string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.x.com/2/users/{userId}/tweets");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetUserFollowersAsync                             */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetUserFollowersAsync(string userId)
        {
            //var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.x.com/2/users/{userId}/followers");
            //request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            //var response = await _http.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            //return await response.Content.ReadAsStringAsync();
            var followers = await _userClient.Users.GetFollowersAsync(userId);
            return JsonSerializer.Serialize(followers);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetUserFollowingAsync                             */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetUserFollowingAsync(string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.x.com/2/users/{userId}/following");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                             GetMentionsAsync                                  */
        /*                                                                               */
        /*********************************************************************************/
        public async Task<string> GetMentionsAsync(string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.x.com/2/users/{userId}/mentions");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        // 1. نشر تغريدة (POST) - الأهم في النسخة المجانية
        public async Task<string> PostTweetAsync(string text)
        {
            //var request = new HttpRequestMessage(HttpMethod.Post, "https://api.x.com/2/tweets");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token); // تأكد من تفعيل OAuth 1.0a في الإعدادات


            //var body = new { text = text };
            //request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            //var response = await _http.SendAsync(request);
            //return await response.Content.ReadAsStringAsync();
            var tweet = await _userClient.Tweets.PublishTweetAsync(text);
            return tweet.Text;
        }

        // 2. متابعة مستخدم (POST)
        public async Task<string> FollowUserAsync(string myUserId, string targetUserId)
        {
            //var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.x.com/2/users/{myUserId}/following");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);

            //var body = new { target_user_id = targetUserId };
            //request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            //var response = await _http.SendAsync(request);
            //return await response.Content.ReadAsStringAsync();
            var success = await _userClient.Users.FollowUserAsync(targetUserId);
            var message = (success != null) ? "Followed Successfully" : "Failed to Follow";
            return message;
        }

        // 3. معرفة استهلاك الكوتا (مهم جداً للنسخة المجانية)
        public async Task<string> GetUsageAsync()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://api.x.com/2/usage/tweets");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            var response = await _http.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> DeleteTweetAsync(string tweetId)
        {
            //var request = new HttpRequestMessage(HttpMethod.Delete, $"https://api.x.com/2/tweets/{tweetId}");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            //var response = await _http.SendAsync(request);
            //return await response.Content.ReadAsStringAsync();
            await _userClient.Tweets.DestroyTweetAsync(long.Parse(tweetId));
            return "Tweet Deleted";
        }

        // 2. إعادة تغريد (Retweet)
        public async Task<string> RetweetAsync(string userId, string tweetId)
        {
            //var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.x.com/2/users/{userId}/retweets");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            //var body = new { tweet_id = tweetId };
            //request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            //var response = await _http.SendAsync(request);
            //return await response.Content.ReadAsStringAsync();
            var success = await _userClient.Tweets.PublishRetweetAsync(long.Parse(tweetId));
            return success != null ? "Retweeted Successfully" : "Failed to retweet";
        }

        // 3. الإعجاب بتغريدة (Like)
        public async Task<string> LikeTweetAsync(string userId, string tweetId)
        {
            //var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.x.com/2/users/{userId}/likes");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            //var body = new { tweet_id = tweetId };
            //request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            //var response = await _http.SendAsync(request);
            //return await response.Content.ReadAsStringAsync();
            //var tweet = await _userClient.Tweets.FavoriteTweetAsync(long.Parse(tweetId));
            //return tweet != null ? "Success" : "Failed";
            try
            {
                // 1. نفذ العملية بدون محاولة تخزينها في متغير إذا كانت void
                await _userClient.Tweets.FavoriteTweetAsync(long.Parse(tweetId));

                // 2. إذا لم يحدث Exception، فالعملية نجحت
                return "Tweet Liked Successfully";
            }
            catch (Exception ex)
            {
                // 3. إذا حدث خطأ (تويتر رفض مثلاً)
                return $"Failed to Like: {ex.Message}";
            }

        }

        // 4. إنشاء قائمة (Lists)
        public async Task<string> CreateListAsync(string name, string description)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.x.com/2/lists");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            var body = new { name = name, description = description };
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var response = await _http.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        // 5. جلب العلامات المرجعية (Bookmarks)
        public async Task<string> GetMyBookmarksAsync(string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.x.com/2/users/{userId}/bookmarks");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            var response = await _http.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetTweetAsync(string tweetId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.x.com/2/tweets/{tweetId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            var response = await _http.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        // 2. البحث عن مستخدم بالـ ID
        public async Task<string> GetUserByIdAsync(string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.x.com/2/users/{userId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            var response = await _http.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        // 3. إلغاء متابعة مستخدم (DELETE)
        public async Task<string> UnfollowUserAsync(string myUserId, string targetUserId)
        {
            //var request = new HttpRequestMessage(HttpMethod.Delete, $"https://api.x.com/2/users/{myUserId}/following/{targetUserId}");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            //var response = await _http.SendAsync(request);
            //return await response.Content.ReadAsStringAsync();
            await _userClient.Users.UnfollowUserAsync(targetUserId);
            return "Unfollowed Successfully";
        }

        // 4. إضافة عضو إلى قائمة
        public async Task<string> AddMemberToListAsync(string listId, string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.x.com/2/lists/{listId}/members");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            var body = new { user_id = userId };
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var response = await _http.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        // 5. إضافة تغريدة للعلامات المرجعية
        public async Task<string> AddBookmarkAsync(string userId, string tweetId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.x.com/2/users/{userId}/bookmarks");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            var body = new { tweet_id = tweetId };
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var response = await _http.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
