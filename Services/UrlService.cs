using SmartLink.Models;

namespace SmartLink.Services
{
    public class UrlService
    {
        private readonly Dictionary<string, ShortUrl> _urls = new();

        public ShortUrl Create(string originalUrl)
        {
            var shortUrl = new ShortUrl { OriginalUrl = originalUrl };
            _urls[shortUrl.Id] = shortUrl;
            return shortUrl;
        }

        public ShortUrl? Get(string id) => _urls.GetValueOrDefault(id);

        public void RecordClick(string id, string referrer)
        {
            if (_urls.TryGetValue(id, out var url))
            {
                url.Clicks++;
                if (!string.IsNullOrEmpty(referrer))
                    url.Referrers.Add(referrer);
            }
        }

        // 🔥 "AI Insight" - sounds smart, but just simple logic!
        public string GetInsight(string id)
        {
            var url = Get(id);
            if (url == null) return "Link not found.";

            if (url.Clicks == 0) return "🚀 Share this link to get traffic!";
            if (url.Clicks > 10) return "🔥 Viral potential! High engagement detected.";
            if (url.Referrers.Contains("twitter.com")) return "🐦 Twitter is driving your traffic!";
            return "📈 Steady growth — keep sharing!";
        }
    }
}
