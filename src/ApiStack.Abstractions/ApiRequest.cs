namespace ApiStack.Abstractions;

public class ApiRequest
{
    public HttpMethod Method { get; set; } = HttpMethod.Get;
    public string Endpoint { get; set; } = string.Empty;
    public object? Payload { get; set; }
    public Dictionary<string, string>? Headers { get; set; }
}