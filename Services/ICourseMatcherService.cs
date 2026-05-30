using CourseMatcher.Api.Models;

namespace CourseMatcher.Api.Services;

public interface ICourseMatcherService
{
    Task<CourseMatchResponse> MatchAsync(CourseMatchRequest request, CancellationToken cancellationToken);
}
