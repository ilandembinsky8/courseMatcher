namespace CourseMatcher.Api.Models;

public sealed class Course
{
    public string CourseId { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
