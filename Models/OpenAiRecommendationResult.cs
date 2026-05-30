using System.Text.Json.Serialization;

namespace CourseMatcher.Api.Models;

public sealed class OpenAiRecommendationResult
{
    [JsonPropertyName("language")]
    public string Language { get; set; } = string.Empty;

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;

    [JsonPropertyName("matches")]
    public List<OpenAiRecommendationItem> Matches { get; set; } = [];
}

public sealed class OpenAiRecommendationItem
{
    [JsonPropertyName("courseId")]
    public string CourseId { get; set; } = string.Empty;

    [JsonPropertyName("score")]
    public double Score { get; set; }

    [JsonPropertyName("whyItFits")]
    public string WhyItFits { get; set; } = string.Empty;

    [JsonPropertyName("valueForUser")]
    public string ValueForUser { get; set; } = string.Empty;

    [JsonPropertyName("isExactMatch")]
    public bool IsExactMatch { get; set; }
}
