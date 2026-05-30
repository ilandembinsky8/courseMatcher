using CourseMatcher.Api.Models;
using CourseMatcher.Api.Options;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace CourseMatcher.Api.Repositories;

public sealed class CsvCourseRepository : ICourseRepository
{
    private const string CacheKey = "courses_csv_cache";
    private readonly CoursesOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly IMemoryCache _cache;

    public CsvCourseRepository(IOptions<CoursesOptions> options, IWebHostEnvironment environment, IMemoryCache cache)
    {
        _options = options.Value;
        _environment = environment;
        _cache = cache;
    }

    public Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken)
    {
        var fullPath = Path.IsPathRooted(_options.CsvPath)
            ? _options.CsvPath
            : Path.Combine(_environment.ContentRootPath, _options.CsvPath);

        var lastWrite = File.Exists(fullPath) ? File.GetLastWriteTimeUtc(fullPath) : DateTime.MinValue;
        var cacheKey = $"{CacheKey}_{fullPath}_{lastWrite.Ticks}";

        if (_cache.TryGetValue<IReadOnlyList<Course>>(cacheKey, out var cached) && cached is not null)
        {
            return Task.FromResult(cached);
        }

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("Courses CSV file was not found.", fullPath);
        }

        using var reader = new StreamReader(fullPath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            IgnoreBlankLines = true,
            TrimOptions = TrimOptions.Trim,
            BadDataFound = null,
            MissingFieldFound = null,
            HeaderValidated = null
        });

        csv.Read();
        csv.ReadHeader();

        var courses = new List<Course>();
        var index = 1;

        while (csv.Read())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var courseId = GetOptionalField(csv, "CourseId");
            if (string.IsNullOrWhiteSpace(courseId))
            {
                courseId = $"course-{index:000}";
            }

            courses.Add(new Course
            {
                CourseId = courseId.Trim(),
                Topic = GetOptionalField(csv, "נושא"),
                CourseName = GetOptionalField(csv, "קורס"),
                Subtitle = GetOptionalField(csv, "כותרת משנה"),
                Audience = GetOptionalField(csv, "קהל יעד"),
                Duration = GetOptionalField(csv, "אורך הקורס הסטנדרטי"),
                Details = GetOptionalField(csv, "פירוט")
            });

            index++;
        }

        _cache.Set(cacheKey, courses, TimeSpan.FromMinutes(10));
        return Task.FromResult<IReadOnlyList<Course>>(courses);
    }

    private static string GetOptionalField(CsvReader csv, string name)
    {
        return csv.TryGetField<string>(name, out var value) ? value?.Trim() ?? string.Empty : string.Empty;
    }
}
