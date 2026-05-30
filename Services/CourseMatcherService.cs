using CourseMatcher.Api.Models;
using CourseMatcher.Api.Repositories;

namespace CourseMatcher.Api.Services;

public sealed class CourseMatcherService : ICourseMatcherService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IOpenAiCourseRecommendationService _openAiService;

    public CourseMatcherService(ICourseRepository courseRepository, IOpenAiCourseRecommendationService openAiService)
    {
        _courseRepository = courseRepository;
        _openAiService = openAiService;
    }

    public async Task<CourseMatchResponse> MatchAsync(CourseMatchRequest request, CancellationToken cancellationToken)
    {
        var courses = await _courseRepository.GetAllAsync(cancellationToken);
        var coursesById = courses.ToDictionary(course => course.CourseId, StringComparer.OrdinalIgnoreCase);
        var aiResult = await _openAiService.RecommendAsync(request.Prompt, courses, request.MaxResults, cancellationToken);

        var matches = aiResult.Matches
            .Where(item => coursesById.ContainsKey(item.CourseId))
            .OrderByDescending(item => item.Score)
            .Take(request.MaxResults)
            .Select(item =>
            {
                var course = coursesById[item.CourseId];

                return new CourseMatchItem
                {
                    CourseId = course.CourseId,
                    Topic = course.Topic,
                    CourseName = course.CourseName,
                    Subtitle = course.Subtitle,
                    Audience = course.Audience,
                    Duration = course.Duration,
                    Details = course.Details,
                    Score = Math.Clamp(item.Score, 0, 1),
                    WhyItFits = item.WhyItFits,
                    ValueForUser = item.ValueForUser,
                    IsExactMatch = item.IsExactMatch
                };
            })
            .ToList();

        return new CourseMatchResponse
        {
            Language = aiResult.Language,
            Summary = aiResult.Summary,
            Matches = matches
        };
    }
}
