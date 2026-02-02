using System.Text.Json.Serialization;
using static SocialMedia.Service.InstagramServiceRSS;

namespace SocialMedia.DTO
{
    public class RssResponse
    {
        [JsonPropertyName("items")]
        public List<RssItem> Items { get; set; } = [];
    }
}
