namespace CourseMatcher.Api.Options;

public sealed class OpenAiOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4.1-mini";
    public string Endpoint { get; set; } = "https://api.openai.com/v1/chat/completions";
    public double Temperature { get; set; } = 0.2;
}
