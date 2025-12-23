using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IndexNowSubmitter.Models;

namespace IndexNowSubmitter.Services
{
    /// <summary>
    /// Service to handle IndexNow API submissions.
    /// </summary>
    public class IndexNowService
    {
        private readonly HttpClient _httpClient;
        private const string IndexNowEndpoint = "https://api.indexnow.org/indexnow";

        public IndexNowService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Submits a list of URLs to IndexNow.
        /// </summary>
        /// <param name="apiKey">The IndexNow API Key.</param>
        /// <param name="keyLocation">The location of the key file (optional).</param>
        /// <param name="urls">The list of URLs to submit.</param>
        public async Task SubmitUrlsAsync(string apiKey, string? keyLocation, List<string> urls)
        {
            if (urls == null || !urls.Any())
            {
                Console.WriteLine("No URLs to submit.");
                return;
            }

            // Group URLs by Host because IndexNow requires 'host' parameter
            var groupedUrls = urls
                .Select(u => new { Uri = new Uri(u), Original = u })
                .GroupBy(u => u.Uri.Host);

            foreach (var group in groupedUrls)
            {
                var host = group.Key;
                var urlList = group.Select(u => u.Original).ToList();

                // Batching: IndexNow allows up to 10,000 URLs, but we'll do smaller batches for safety and progress logging
                int batchSize = 1000;
                for (int i = 0; i < urlList.Count; i += batchSize)
                {
                    var batch = urlList.Skip(i).Take(batchSize).ToList();
                    await SubmitBatchAsync(host, apiKey, keyLocation, batch);
                }
            }
        }

        private async Task SubmitBatchAsync(string host, string key, string? keyLocation, List<string> batch)
        {
            try
            {
                var request = new IndexNowRequest
                {
                    Host = host,
                    Key = key,
                    KeyLocation = keyLocation,
                    UrlList = batch
                };

                // Use UnsafeRelaxedJsonEscaping to prevent unnecessary escaping of URLs
                var options = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    WriteIndented = true // Useful for debugging
                };

                var json = JsonSerializer.Serialize(request, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                Console.WriteLine($"Submitting batch of {batch.Count} URLs for host {host}...");
               // Console.WriteLine($"[Debug] Request JSON: {json}"); // Log the actual JSON being sent
                
                var response = await _httpClient.PostAsync(IndexNowEndpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Successfully submitted {batch.Count} URLs. Status: {response.StatusCode}");
                }
                else
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Failed to submit batch. Status: {response.StatusCode}. Details: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception during submission: {ex.Message}");
            }
        }
    }
}
