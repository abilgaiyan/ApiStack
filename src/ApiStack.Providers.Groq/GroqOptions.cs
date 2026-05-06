namespace ApiStack.Providers.Groq;

public class GroqOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.groq.com/v1/";
}
