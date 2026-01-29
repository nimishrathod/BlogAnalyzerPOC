using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace BlogAnalyzer.Api.Services;

public class BlogService(HttpClient httpClient)
{
    public async Task<string> GetBlogContentAsync(string slug)
    {
        var response = await httpClient.GetAsync(slug);
        response.EnsureSuccessStatusCode();

        var htmlContent = await response.Content.ReadAsStringAsync();

        return ExtractArticleContent(htmlContent);
    }

    private static string ExtractArticleContent(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Remove script and style elements
        doc.DocumentNode.Descendants()
            .Where(n => n.Name == "script" || n.Name == "style")
            .ToList()
            .ForEach(n => n.Remove());

        // Try to find main article content
        var articleNode = doc.DocumentNode.SelectSingleNode("//article")
            ?? doc.DocumentNode.SelectSingleNode("//main")
            ?? doc.DocumentNode.SelectSingleNode("//body");

        if (articleNode == null) return "Could not extract article content";

        var text = articleNode.InnerText;

        // Remove extra whitespace
        text = Regex.Replace(text, @"\s+", " ");

        return text.Trim();
    }
}