using System.ComponentModel.DataAnnotations;

namespace CourseMatcher.Api.Models;

public sealed class CourseMatchRequest
{
    [Required]
    [MinLength(5)]
    public string Prompt { get; set; } = string.Empty;

    [Range(1, 10)]
    public int MaxResults { get; set; } = 3;
}
