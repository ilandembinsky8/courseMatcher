using CourseMatcher.Api.Models;

namespace CourseMatcher.Api.Repositories;

public interface ICourseRepository
{
    Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken);
}
