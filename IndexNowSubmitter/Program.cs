using IndexNowSubmitter.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IndexNowSubmitter
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            
            // Resolve services
            var urlProvider = host.Services.GetRequiredService<UrlProvider>();
            var indexNowService = host.Services.GetRequiredService<IndexNowService>();

            Console.WriteLine("=============================================");
            Console.WriteLine("       IndexNow Bulk Submitter");
            Console.WriteLine("=============================================");
            Console.WriteLine();

            // 1. Get API Key (Asked once)
            Console.Write("Please enter your IndexNow API Key: ");
            var apiKey = Console.ReadLine()?.Trim();

            while (string.IsNullOrEmpty(apiKey))
            {
                Console.WriteLine("API Key cannot be empty.");
                Console.Write("Please enter your IndexNow API Key: ");
                apiKey = Console.ReadLine()?.Trim();
            }

            // 2. Get Key Location (Asked once)
            Console.WriteLine();
            Console.Write("Please enter your Key Location (optional, e.g., https://example.com/your-key.txt): ");
            var keyLocation = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(keyLocation)) keyLocation = null;

            while (true)
            {
                // 3. Get Source (Sitemap URL, File Path, or Single URL)
                Console.WriteLine();
                Console.WriteLine("Please enter one of the following (or type 'exit' to quit):");
                Console.WriteLine(" - A Sitemap URL (e.g., https://example.com/sitemap.xml)");
                Console.WriteLine(" - A local file path containing URLs (one per line)");
                Console.WriteLine(" - A single URL to submit");
                Console.Write("Input: ");
                var input = Console.ReadLine()?.Trim();

                if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Input cannot be empty.");
                    continue;
                }

                try
                {
                    // 4. Process Input
                    Console.WriteLine();
                    Console.WriteLine("Processing input...");
                    var urls = await urlProvider.GetUrlsAsync(input);

                    if (urls.Count == 0)
                    {
                        Console.WriteLine("No valid URLs found to submit.");
                    }
                    else
                    {
                        Console.WriteLine($"Found {urls.Count} unique URLs.");
                        
                        // 5. Submit
                        Console.WriteLine("Starting submission...");
                        await indexNowService.SubmitUrlsAsync(apiKey!, keyLocation, urls);
                        
                        Console.WriteLine();
                        Console.WriteLine("Operation completed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Exiting application...");
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) =>
                {
                    services.AddHttpClient<UrlProvider>();
                    services.AddHttpClient<IndexNowService>();
                });
    }
}
