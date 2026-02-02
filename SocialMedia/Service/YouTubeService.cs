using SocialMedia.Interface;

namespace SocialMedia.Service
{
    public class YouTubeService : IYouTubeService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _channelId;

        public YouTubeService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["YouTube:ApiKey"];
            _channelId = config["YouTube:ChannelId"];
        }
        // لنك العرض خارخ الموقع
        //////www.youtube.com/watch?v=VIDEO_ID
        // طريقة العرض داخل الموقع
//        <iframe
//  width = "560"
//  height="315"
//  src="https://www.youtube.com/embed/YL9t6OzEp20"
//  frameborder="0"
//  allowfullscreen>
//</iframe>
        public async Task<string> GetChannelVideosAsync()
        {
            var url =
                $"https://www.googleapis.com/youtube/v3/search" +
                $"?part=snippet" +
                $"&channelId={_channelId}" +
                $"&maxResults=10" +
                $"&order=date" +
                $"&type=video" +
                $"&key={_apiKey}";
        
            var response = await _http.GetAsync(url);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}
