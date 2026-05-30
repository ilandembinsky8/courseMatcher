# CourseMatcher.Api

ASP.NET Core Web API that receives a user prompt and returns matching courses from a CSV catalog using OpenAI.

## Run locally

```bash
setx OPENAI_API_KEY "your_key_here"
dotnet restore
dotnet run
```

Open Swagger in development and call:

```http
POST /api/course-matcher/match
```

Body:

```json
{
  "prompt": "אני בעל עסק לצילום עם 3 עובדים. איך אני יכול להשתמש בבינה מלאכותית בעסק באופן יותר יעיל?",
  "maxResults": 3
}
```

## Configuration

In `appsettings.json`:

```json
{
  "Courses": {
    "CsvPath": "Data/courses.csv"
  },
  "OpenAI": {
    "ApiKey": "",
    "Model": "gpt-4.1-mini",
    "Endpoint": "https://api.openai.com/v1/chat/completions",
    "Temperature": 0.2
  }
}
```

Prefer setting the key with an environment variable named `OPENAI_API_KEY`.

## CSV columns

The CSV supports these columns:

- CourseId
- נושא
- קורס
- כותרת משנה
- קהל יעד
- אורך הקורס הסטנדרטי
- פירוט

If `CourseId` is missing, the API generates ids like `course-001`.
