namespace CourseMatcher.Api.Models;

public sealed class CourseMatchResponse
{
    public string Language { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<CourseMatchItem> Matches { get; set; } = [];
}

public sealed class CourseMatchItem
{
    public string CourseId { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public double Score { get; set; }
    public string WhyItFits { get; set; } = string.Empty;
    public string ValueForUser { get; set; } = string.Empty;
    public bool IsExactMatch { get; set; }
}
