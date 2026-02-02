using System.Text.Json.Serialization;

namespace SocialMedia.DTO
{
    public class RssItem
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("image")]
        public string? Image { get; set; }

        [JsonPropertyName("link")]
        public string? Link { get; set; }
    }
}
