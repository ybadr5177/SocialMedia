namespace SocialMedia.Service.MetaService
{
    public class FacebookPageService
    {
        private readonly HttpClient _http;

        public FacebookPageService(HttpClient http)
        {
            _http = http;
        }

        // 1️⃣ Get Pages
        public async Task<string> GetPagesAsync(string userToken)
        {
            return await _http.GetStringAsync(
                $"https://graph.facebook.com/v20.0/me/accounts?access_token={userToken}"
            );
        }

        // 2️⃣ Create Post
        public async Task<string> CreatePostAsync( string pageId, string pageToken, string message)
        {
            var data = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "message", message },
            { "access_token", pageToken }
        });

            var res = await _http.PostAsync(
                $"https://graph.facebook.com/v20.0/{pageId}/feed",
                data
            );

            return await res.Content.ReadAsStringAsync();
        }

        // 3️⃣ Get Page Posts
        public async Task<string> GetPostsAsync(string pageId, string pageToken)
        {
            return await _http.GetStringAsync(
                $"https://graph.facebook.com/v20.0/{pageId}/posts?access_token={pageToken}"
            );
        }
        public async Task<string> GetPostsWithPagingAsync(string pageId, string pageToken, string afterCursor = null)
        {
            string url = $"https://graph.facebook.com/v20.0/{pageId}/posts?access_token={pageToken}";
            if (!string.IsNullOrEmpty(afterCursor)) url += $"&after={afterCursor}";

            return await _http.GetStringAsync(url);
        }

        // 4️⃣ Get Comments
        public async Task<string> GetCommentsAsync(string postId, string pageToken)
        {
            return await _http.GetStringAsync(
                $"https://graph.facebook.com/v20.0/{postId}/comments?access_token={pageToken}"
            );
        }

        // 5️⃣ Reply to Comment
        public async Task<string> ReplyToCommentAsync(
            string commentId,
            string message,
            string pageToken)
        {
            var data = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "message", message },
            { "access_token", pageToken }
        });

            var res = await _http.PostAsync(
                $"https://graph.facebook.com/v20.0/{commentId}/comments",
                data
            );

            return await res.Content.ReadAsStringAsync();
        }
        public async Task<string> EditPostAsync(string postId, string pageToken, string message)
        {
            var data = new FormUrlEncodedContent(new Dictionary<string, string>
    {
        { "message", message },
        { "access_token", pageToken }
    });

            var res = await _http.PostAsync($"https://graph.facebook.com/v20.0/{postId}", data);
            return await res.Content.ReadAsStringAsync();
        }
        public async Task<string> DeletePostAsync(string postId, string pageToken)
        {
            var res = await _http.DeleteAsync($"https://graph.facebook.com/v20.0/{postId}?access_token={pageToken}");
            return await res.Content.ReadAsStringAsync();
        }
    }
}
