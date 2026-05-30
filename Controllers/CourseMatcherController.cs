using CourseMatcher.Api.Models;
using CourseMatcher.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CourseMatcher.Api.Controllers;

[ApiController]
[Route("api/course-matcher")]
[EnableRateLimiting("CourseMatcher")]
public sealed class CourseMatcherController : ControllerBase
{
    private readonly ICourseMatcherService _courseMatcherService;

    public CourseMatcherController(ICourseMatcherService courseMatcherService)
    {
        _courseMatcherService = courseMatcherService;
    }

    [HttpPost("match")]
    public async Task<ActionResult<CourseMatchResponse>> Match([FromBody] CourseMatchRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var response = await _courseMatcherService.MatchAsync(request, cancellationToken);
        return Ok(response);
    }
}
