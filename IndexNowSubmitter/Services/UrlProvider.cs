using System.Xml.Linq;

namespace IndexNowSubmitter.Services
{
    /// <summary>
    /// Provides functionality to extract URLs from various sources like files, sitemaps, or direct input.
    /// </summary>
    public class UrlProvider
    {
        private readonly HttpClient _httpClient;

        public UrlProvider(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Extracts a list of URLs from the given input string.
        /// The input can be a local file path, a sitemap URL, or a direct URL.
        /// </summary>
        /// <param name="input">The input string provided by the user.</param>
        /// <returns>A list of valid URLs.</returns>
        public async Task<List<string>> GetUrlsAsync(string input)
        {
            var urls = new List<string>();

            if (File.Exists(input))
            {
                // It's a local file
                Console.WriteLine($"Reading URLs from file: {input}");
                var lines = await File.ReadAllLinesAsync(input);
                foreach (var line in lines)
                {
                    if (Uri.TryCreate(line.Trim(), UriKind.Absolute, out _))
                    {
                        urls.Add(line.Trim());
                    }
                }
            }
            else if (Uri.TryCreate(input, UriKind.Absolute, out var uri))
            {
                // It's a URL
                if (input.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || input.Contains("sitemap"))
                {
                    // Assume it's a sitemap
                    Console.WriteLine($"Fetching sitemap: {input}");
                    urls.AddRange(await ParseSitemapAsync(input));
                }
                else
                {
                    // It's a single URL
                    Console.WriteLine($"Adding single URL: {input}");
                    urls.Add(input);
                }
            }
            else
            {
                Console.WriteLine("Input is neither a valid file path nor a valid URL.");
            }

            return urls.Distinct().ToList();
        }

        private async Task<List<string>> ParseSitemapAsync(string sitemapUrl)
        {
            var urls = new List<string>();
            try
            {
                var sitemapXml = await _httpClient.GetStringAsync(sitemapUrl);
                var xdoc = XDocument.Parse(sitemapXml);
                
                XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

                // Handle standard sitemap
                var urlElements = xdoc.Descendants(ns + "url");
                foreach (var element in urlElements)
                {
                    var loc = element.Element(ns + "loc")?.Value;
                    if (!string.IsNullOrEmpty(loc))
                    {
                        urls.Add(loc);
                    }
                }

                // Handle sitemap index (recursive sitemaps) - optional, but good for robustness
                // For simplicity in this version, we might just look for <loc> inside <sitemap> too if needed, 
                // but standard sitemap usually has <url><loc>. 
                // If it's a sitemap index, it has <sitemap><loc>.
                var sitemapElements = xdoc.Descendants(ns + "sitemap");
                if (sitemapElements.Any())
                {
                    Console.WriteLine("Detected Sitemap Index. Fetching child sitemaps...");
                    foreach(var element in sitemapElements)
                    {
                         var loc = element.Element(ns + "loc")?.Value;
                         if(!string.IsNullOrEmpty(loc))
                         {
                             urls.AddRange(await ParseSitemapAsync(loc));
                         }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing sitemap {sitemapUrl}: {ex.Message}");
            }
            return urls;
        }
    }
}
