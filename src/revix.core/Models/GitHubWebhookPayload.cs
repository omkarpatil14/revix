using System.Text.Json.Serialization;

namespace Revix.Core.Models;

public class GitHubWebhookPayload
{
    [JsonPropertyName("action")]
    public string Action { get; set; } = null!;

    [JsonPropertyName("number")]
    public int PrNumber { get; set; }

    [JsonPropertyName("pull_request")]
    public PullRequestInfo PullRequest { get; set; } = null!;

    [JsonPropertyName("repository")]
    public RepositoryInfo Repository { get; set; } = null!;
}

public class PullRequestInfo
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = null!;

    [JsonPropertyName("head")]
    public HeadInfo Head { get; set; } = null!;
}

public class HeadInfo
{
    [JsonPropertyName("sha")]
    public string Sha { get; set; } = null!;
}

public class RepositoryInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("owner")]
    public OwnerInfo Owner { get; set; } = null!;
}

public class OwnerInfo
{
    [JsonPropertyName("login")]
    public string Login { get; set; } = null!;
}

public class IssueCommentPayload
{
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    [JsonPropertyName("issue")]
    public IssueInfo? Issue { get; set; }

    [JsonPropertyName("comment")]
    public CommentInfo? Comment { get; set; }

    [JsonPropertyName("repository")]
    public RepositoryInfo? Repository { get; set; }
}

public class IssueInfo
{
    [JsonPropertyName("number")]
    public int Number { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("pull_request")]
    public PullRequestLink? PullRequest { get; set; }
}

public class PullRequestLink
{
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public class CommentInfo
{
    [JsonPropertyName("body")]
    public string? Body { get; set; }
}