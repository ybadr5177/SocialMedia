using Microsoft.AspNetCore.Mvc;
using SocialMedia.DTO;
using System.Text.RegularExpressions;
using System.Xml;
using static SocialMedia.Service.InstagramServiceRSS;
using System.Net.Http.Json;

namespace SocialMedia.Service
{
    public class InstagramServiceRSS
    {
        private readonly HttpClient _http;

        public InstagramServiceRSS(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<RssItem>> GetRssAsync(string rssUrl)
        {
            var response = await _http.GetAsync(rssUrl);
            response.EnsureSuccessStatusCode();
            var contentString = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Response Content:");
            Console.WriteLine(contentString);

            Console.WriteLine($"Response Status Code: {response.Content}");
            var rssData = await response.Content.ReadFromJsonAsync<RssResponse>();
            return rssData?.Items ?? [];
        }
        public async Task<List<RssItem>> GetYoutubeAsync(string rssUrl)
        {
            var response = await _http.GetAsync(rssUrl);
            response.EnsureSuccessStatusCode();
            var contentString = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Response Content:");
            Console.WriteLine(contentString);

            Console.WriteLine($"Response Status Code: {response.Content}");
            var rssData = await response.Content.ReadFromJsonAsync<RssResponse>();
            return rssData?.Items ?? [];
        }
    }
}

