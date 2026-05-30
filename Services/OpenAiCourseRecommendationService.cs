using CourseMatcher.Api.Models;
using CourseMatcher.Api.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CourseMatcher.Api.Services;

public sealed class OpenAiCourseRecommendationService : IOpenAiCourseRecommendationService
{
    private readonly HttpClient _httpClient;
    private readonly OpenAiOptions _options;
    private readonly JsonSerializerOptions _jsonOptions;

    public OpenAiCourseRecommendationService(HttpClient httpClient, IOptions<OpenAiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    public async Task<OpenAiRecommendationResult> RecommendAsync(string userPrompt, IReadOnlyList<Course> courses, int maxResults, CancellationToken cancellationToken)
    {
        var apiKey = _options.ApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? string.Empty;
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("OpenAI API key is missing. Set OpenAI:ApiKey or OPENAI_API_KEY.");
        }

        var courseIds = courses.Select(course => course.CourseId).ToArray();
        var schema = BuildResponseSchema(courseIds);
        var catalog = courses.Select(course => new
        {
            course.CourseId,
            course.Topic,
            course.CourseName,
            course.Subtitle,
            course.Audience,
            course.Duration,
            course.Details
        });

        
        var systemPrompt =
        "You are a course recommendation engine. Return JSON only. " +
        "Recommend only courseIds that exist in the supplied catalog. " +
        "Do not invent course names, duration, audience, topics, or details. " +
        "The server will copy all course text from the CSV. " +
        "Your job is only to select courseIds, score them, and explain why they fit. " +
        "Answer in the same language as the user prompt. " +
        "When explaining the fit, use the person's actual context from the prompt naturally and do not refer to them as 'the user'.";

        var userContent = JsonSerializer.Serialize(new
        {
            userPrompt,
            maxResults,
            catalog
        }, _jsonOptions);

        var payload = new
        {
            model = _options.Model,
            temperature = _options.Temperature,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userContent }
            },
            response_format = new
            {
                type = "json_schema",
                json_schema = new
                {
                    name = "course_recommendation_result",
                    strict = true,
                    schema
                }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, _options.Endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(payload, _jsonOptions), Encoding.UTF8, "application/json");

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"OpenAI request failed with status {(int)response.StatusCode}: {responseText}");
        }

        using var document = JsonDocument.Parse(responseText);
        var content = document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("OpenAI returned an empty response.");
        }

        var result = JsonSerializer.Deserialize<OpenAiRecommendationResult>(content, _jsonOptions);
        return result ?? throw new InvalidOperationException("OpenAI response could not be parsed.");
    }

    private static JsonObject BuildResponseSchema(string[] courseIds)
    {
        return new JsonObject
        {
            ["type"] = "object",
            ["additionalProperties"] = false,
            ["properties"] = new JsonObject
            {
                ["language"] = new JsonObject
                {
                    ["type"] = "string"
                },
                ["summary"] = new JsonObject
                {
                    ["type"] = "string"
                },
                ["matches"] = new JsonObject
                {
                    ["type"] = "array",
                    ["items"] = new JsonObject
                    {
                        ["type"] = "object",
                        ["additionalProperties"] = false,
                        ["properties"] = new JsonObject
                        {
                            ["courseId"] = new JsonObject
                            {
                                ["type"] = "string",
                                ["enum"] = new JsonArray(courseIds.Select(id => JsonValue.Create(id)).ToArray())
                            },
                            ["score"] = new JsonObject
                            {
                                ["type"] = "number"
                            },
                            ["whyItFits"] = new JsonObject
                            {
                                ["type"] = "string"
                            },
                            ["valueForUser"] = new JsonObject
                            {
                                ["type"] = "string"
                            },
                            ["isExactMatch"] = new JsonObject
                            {
                                ["type"] = "boolean"
                            }
                        },
                        ["required"] = new JsonArray("courseId", "score", "whyItFits", "valueForUser", "isExactMatch")
                    }
                }
            },
            ["required"] = new JsonArray("language", "summary", "matches")
        };
    }
}
