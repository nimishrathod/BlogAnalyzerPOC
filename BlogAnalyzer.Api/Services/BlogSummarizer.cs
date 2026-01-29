using Microsoft.Extensions.AI;

namespace BlogAnalyzer.Api.Services;

public class BlogSummarizer(IChatClient chatClient)
{
    public async Task<string> SummarizeBlogAsync(string blogContent)
    {
        var prompt = $@"
        You are a blog content assistant. Summarize the following blog post as one of the following categories: Technology, Business, Programming, Architecture, DevOps, Cloud, Security, General.
        Only those eight values are allowed. Be as concise as possible. I want a 1-word response with one of these options: Technology, Business, Programming, Architecture, DevOps, Cloud, Security, General.

        The blog content is: {blogContent}
        ";

        var response = await chatClient.GetResponseAsync<string>(prompt);

        string? responseText = response.Text;

        if (string.IsNullOrWhiteSpace(responseText)) return "General";

        var category = responseText.Trim() switch
        {
            var s when s.Contains("Technology", StringComparison.OrdinalIgnoreCase) => "Technology",
            var s when s.Contains("Business", StringComparison.OrdinalIgnoreCase) => "Business",
            var s when s.Contains("Programming", StringComparison.OrdinalIgnoreCase) => "Programming",
            var s when s.Contains("Architecture", StringComparison.OrdinalIgnoreCase) => "Architecture",
            var s when s.Contains("DevOps", StringComparison.OrdinalIgnoreCase) => "DevOps",
            var s when s.Contains("Cloud", StringComparison.OrdinalIgnoreCase) => "Cloud",
            var s when s.Contains("Security", StringComparison.OrdinalIgnoreCase) => "Security",
            var s when s.Contains("General", StringComparison.OrdinalIgnoreCase) => "General",
            _ => "General"
        };

        return category;
    }
}