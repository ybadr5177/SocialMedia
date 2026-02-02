using SocialMedia.DTO.Meta;

namespace SocialMedia.Helpers
{
    public class MetaTokenHelper
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public MetaTokenHelper(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<MetaLongTokenResponse> ExchangeLongLivedTokenAsync(string shortToken)
        {
            var url =
                "https://graph.facebook.com/v20.0/oauth/access_token" +
                $"?grant_type=fb_exchange_token" +
                $"&client_id={_config["Meta:AppId"]}" +
                $"&client_secret={_config["Meta:AppSecret"]}" +
                $"&fb_exchange_token={shortToken}";

            var res = await _http.GetFromJsonAsync<MetaLongTokenResponse>(url);
            return res!;
        }
        public async Task<bool> IsTokenValidAsync(string accessToken)
        {
            var url = $"https://graph.facebook.com/debug_token?input_token={accessToken}&access_token={_config["Meta:AppId"]}|{_config["Meta:AppSecret"]}";
            var res = await _http.GetFromJsonAsync<MetaDebugTokenResponse>(url);
            return res?.Data?.IsValid ?? false;
        }

        // تجديد token تلقائي
        public async Task<string> RefreshTokenIfNeededAsync(string accessToken)
        {
            var url = $"https://graph.facebook.com/debug_token?input_token={accessToken}&access_token={_config["Meta:AppId"]}|{_config["Meta:AppSecret"]}";
            var res = await _http.GetFromJsonAsync<MetaDebugTokenResponse>(url);

            if (res == null || !res.Data.IsValid)
                throw new Exception("Token غير صالح");

            // لو باقي أقل من 5 أيام نجدد
            var expireTime = DateTimeOffset.FromUnixTimeSeconds(res.Data.ExpiresAt);
            if (expireTime - DateTimeOffset.UtcNow < TimeSpan.FromDays(5))
            {
                var longToken = await ExchangeLongLivedTokenAsync(accessToken);
                return longToken.access_token;
            }

            return accessToken;
        }
    }
}

