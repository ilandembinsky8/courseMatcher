using CourseMatcher.Api.Options;
using CourseMatcher.Api.Repositories;
using CourseMatcher.Api.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<CoursesOptions>(builder.Configuration.GetSection("Courses"));
builder.Services.Configure<OpenAiOptions>(builder.Configuration.GetSection("OpenAI"));

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IOpenAiCourseRecommendationService, OpenAiCourseRecommendationService>();
builder.Services.AddSingleton<ICourseRepository, CsvCourseRepository>();
builder.Services.AddScoped<ICourseMatcherService, CourseMatcherService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PublicSite", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .SetIsOriginAllowed(_ => true);
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("CourseMatcher", limiterOptions =>
    {
        limiterOptions.PermitLimit = 30;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 5;
    });
});

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseCors("PublicSite");
app.UseRateLimiter();
app.MapControllers();
app.Run();
