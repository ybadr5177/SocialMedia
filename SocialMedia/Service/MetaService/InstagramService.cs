namespace SocialMedia.Service.MetaService
{
    public class InstagramService
    {
        private readonly HttpClient _http;

        public InstagramService(HttpClient http)
        {
            _http = http;
        }

        // 1️⃣ Get IG Account
        public async Task<string> GetAccountAsync(string igUserId, string token)
        {
            return await _http.GetStringAsync(
                $"https://graph.facebook.com/v20.0/{igUserId}" +
                $"?fields=id,username,followers_count,media_count" +
                $"&access_token={token}"
            );
        }

        // 2️⃣ Get Media
        public async Task<string> GetMediaAsync(string igUserId, string token)
        {
            return await _http.GetStringAsync(
                $"https://graph.facebook.com/v20.0/{igUserId}/media" +
                $"?fields=id,caption,media_type,media_url" +
                $"&access_token={token}"
            );
        }

        // 3️⃣ Create Media Container
        public async Task<string> CreateMediaAsync( string igUserId, string imageUrl, string caption,
            string token)
        {
            var data = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "image_url", imageUrl },
            { "caption", caption },
            { "access_token", token }
        });

            var res = await _http.PostAsync(
                $"https://graph.facebook.com/v20.0/{igUserId}/media",
                data
            );

            return await res.Content.ReadAsStringAsync();
        }

        // 4️⃣ Publish Media
        public async Task<string> PublishMediaAsync( string igUserId, string creationId, string token)
        {
            var data = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "creation_id", creationId },
            { "access_token", token }
        });

            var res = await _http.PostAsync(
                $"https://graph.facebook.com/v20.0/{igUserId}/media_publish",
                data
            );

            return await res.Content.ReadAsStringAsync();
        }
        public async Task<string> DeleteMediaAsync(string mediaId, string token)
        {
            var res = await _http.DeleteAsync($"https://graph.facebook.com/v20.0/{mediaId}?access_token={token}");
            return await res.Content.ReadAsStringAsync();
        }
        public async Task<string> GetMediaWithPagingAsync(string igUserId, string token, string afterCursor = null)
        {
            string url = $"https://graph.facebook.com/v20.0/{igUserId}/media?fields=id,caption,media_type,media_url&access_token={token}";
            if (!string.IsNullOrEmpty(afterCursor)) url += $"&after={afterCursor}";
            return await _http.GetStringAsync(url);
        }
    }
}
