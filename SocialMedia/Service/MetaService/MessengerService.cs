namespace SocialMedia.Service.MetaService
{
    public class MessengerService
    {
        private readonly HttpClient _http;

        public MessengerService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> SendMessageAsync(
            string pageToken,
            string recipientId,
            string message)
        {
            var payload = new
            {
                recipient = new { id = recipientId },
                message = new { text = message }
            };

            var json = JsonContent.Create(payload);

            var res = await _http.PostAsync(
                $"https://graph.facebook.com/v20.0/me/messages?access_token={pageToken}",
                json
            );

            return await res.Content.ReadAsStringAsync();
        }
        public async Task<string> SendImageAsync(string pageToken, string recipientId, string imageUrl)
        {
            var payload = new
            {
                recipient = new { id = recipientId },
                message = new { attachment = new { type = "image", payload = new { url = imageUrl } } }
            };
            var json = JsonContent.Create(payload);
            var res = await _http.PostAsync($"https://graph.facebook.com/v20.0/me/messages?access_token={pageToken}", json);
            return await res.Content.ReadAsStringAsync();
        }
    }
}
