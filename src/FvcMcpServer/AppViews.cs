using System.IO;
using ModelContextProtocol.Server;

namespace FvcMcpServer
{
    /// <summary>
    /// MCP Apps views (SEP-1865): HTML pages a host such as Claude shows inline with a tool's
    /// result. A tool names its view with _meta.ui.resourceUri; hosts without MCP Apps ignore it.
    /// </summary>
    [McpServerResourceType]
    public class AppViews
    {
        public const string SearchResultsUri = "ui://fvc/search-results";

        [McpServerResource(UriTemplate = SearchResultsUri, Name = "search_results_view", MimeType = "text/html;profile=mcp-app")]
        public static string SearchResults() => Load("search-results.html");

        static string Load(string name)
        {
            using var stream = typeof(AppViews).Assembly.GetManifestResourceStream("FvcMcpServer.Views." + name);
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
