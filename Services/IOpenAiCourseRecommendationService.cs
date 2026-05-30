using CourseMatcher.Api.Models;

namespace CourseMatcher.Api.Services;

public interface IOpenAiCourseRecommendationService
{
    Task<OpenAiRecommendationResult> RecommendAsync(string userPrompt, IReadOnlyList<Course> courses, int maxResults, CancellationToken cancellationToken);
}
