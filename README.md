# IndexNow Bulk Submitter

A .NET Core 8.0 Console Application to facilitate bulk submission of URLs to the [IndexNow API](https://www.indexnow.org/). This tool allows webmasters and SEO specialists to easily submit URLs for indexing to all participating search engines (including **Bing**, **Yandex**, **Naver**, **Seznam.cz**, etc.) by providing an API Key and a list of URLs via a sitemap, a local file, or a direct URL entry.

## Features

- **Universal Support**: Submits to the generic `api.indexnow.org` endpoint, automatically notifying all participating search engines.
- **Bulk Submission**: Submit thousands of URLs in batches (automatically handled).
- **Multiple Input Sources**:
  - **Sitemap XML**: Automatically parses standard sitemaps (and recursive sitemap indexes) to extract URLs.
  - **Local File**: Reads URLs from a local text file (one URL per line).
  - **Single URL**: Supports submitting a single URL directly.
- **Continuous Mode**: Allows submitting multiple sitemaps or files in a single session without restarting the application.
- **Key Location Support**: Supports providing a custom `keyLocation` (URL where the key file is hosted), which is often required for verification.
- **Robust Error Handling**:
  - Automatic JSON escaping fixes (using `UnsafeRelaxedJsonEscaping`) to prevent URL encoding issues.
  - Debug logging for API requests to help troubleshoot submission errors.
- **Automatic Grouping**: Automatically groups URLs by host to comply with IndexNow API requirements.
- **Open Source**: Built with .NET 8.0, fully commented, and ready for extension.

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) installed on your machine.
- A valid **IndexNow API Key**. You can generate one at [Bing Webmaster Tools](https://www.bing.com/indexnow) or any other participating search engine's webmaster tools.

## Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/IndexNowSubmitter.git
   ```
2. Navigate to the project directory:
   ```bash
   cd IndexNowSubmitter
   ```
3. Build the solution:
   ```bash
   dotnet build
   ```

## Usage

1. Run the application:
   ```bash
   cd IndexNowSubmitter
   dotnet run
   ```

2. Follow the on-screen prompts:
   - **Step 1**: Enter your IndexNow API Key (asked once per session).
   - **Step 2**: Enter your Key Location URL (optional, e.g., `https://example.com/your-key.txt`).
   - **Step 3**: Enter the source of your URLs. This can be:
     - A full URL to an XML Sitemap (e.g., `https://example.com/sitemap.xml`).
     - An absolute or relative path to a local text file containing URLs (e.g., `C:\urls.txt`).
     - A single URL (e.g., `https://example.com/new-page`).
     - Type `exit` to quit the application.

3. The application will parse the input, validate the URLs, and submit them to the IndexNow API in batches. After completion, it will loop back to Step 3, allowing you to submit more URLs.

## Project Structure

- **IndexNowSubmitter**: Main console application project.
  - **Models**: Contains data models (e.g., `IndexNowRequest`).
  - **Services**: Contains business logic.
    - `IndexNowService.cs`: Handles HTTP requests to the IndexNow API with proper JSON serialization and error logging.
    - `UrlProvider.cs`: Handles parsing of sitemaps and local files.
  - `Program.cs`: Entry point and user interaction logic (CLI loop).

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the Project
2. Create your Feature Branch (`git checkout -b feature/AmazingFeature`)
3. Commit your Changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the Branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Disclaimer

This tool is provided "as is" without warranty of any kind. Please ensure you comply with the IndexNow protocol guidelines when using this tool.
