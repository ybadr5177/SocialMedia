using SocialMedia.DTO.Meta;

namespace SocialMedia.Service.MetaService
{
    public class MetaAuthService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public MetaAuthService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<string> DebugTokenAsync(string accessToken)
        {
            var url =
                $"https://graph.facebook.com/debug_token" +
                $"?input_token={accessToken}" +
                $"&access_token={accessToken}";

            return await _http.GetStringAsync(url);
        }

        public async Task<string> GetMeAsync(string accessToken)
        {
            return await _http.GetStringAsync(
                $"https://graph.facebook.com/me?fields=id,name&access_token={accessToken}"
            );
        }
        // إنشاء رابط OAuth Login
        public string GetLoginUrl(string redirectUri, string state)
        {
            var appId = _config["Meta:AppId"];
            var scope = "pages_show_list,pages_read_engagement,pages_manage_posts,pages_messaging,instagram_basic,instagram_content_publish";
            return $"https://www.facebook.com/v20.0/dialog/oauth?client_id={appId}&redirect_uri={redirectUri}&state={state}&scope={scope}&response_type=code";
        }

        // استبدال code بـ access token
        public async Task<MetaShortTokenResponse> ExchangeCodeForTokenAsync(string code, string redirectUri)
        {
            var url =
                $"https://graph.facebook.com/v20.0/oauth/access_token?" +
                $"client_id={_config["Meta:AppId"]}" +
                $"&redirect_uri={redirectUri}" +
                $"&client_secret={_config["Meta:AppSecret"]}" +
                $"&code={code}";

            return await _http.GetFromJsonAsync<MetaShortTokenResponse>(url)!;
        }
    }
}

