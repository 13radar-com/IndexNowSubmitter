using System.Text.Json.Serialization;

namespace IndexNowSubmitter.Models
{
    /// <summary>
    /// Represents the payload to be sent to the IndexNow API.
    /// </summary>
    public class IndexNowRequest
    {
        /// <summary>
        /// Gets or sets the host name of the website (e.g., "www.example.com").
        /// </summary>
        [JsonPropertyName("host")]
        public string Host { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the key to prove ownership of the domain.
        /// </summary>
        [JsonPropertyName("key")]
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the location of the key file on the server (optional).
        /// </summary>
        [JsonPropertyName("keyLocation")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? KeyLocation { get; set; }

        /// <summary>
        /// Gets or sets the list of URLs to be indexed.
        /// </summary>
        [JsonPropertyName("urlList")]
        public List<string> UrlList { get; set; } = new List<string>();
    }
}
