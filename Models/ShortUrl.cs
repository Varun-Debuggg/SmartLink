namespace SmartLink.Models
{
    public class ShortUrl
    {
        public string Id { get; set; } = Guid.NewGuid().ToString()[..6]; // e.g. "a3f9b2"
        public string OriginalUrl { get; set; } = string.Empty;
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public int Clicks { get; set; }
        public List<string> Referrers { get; set; } = new();
    }
}
