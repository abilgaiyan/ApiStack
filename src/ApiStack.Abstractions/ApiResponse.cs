using System.Net;

namespace ApiStack.Abstractions;

public class ApiResponse
{
    public HttpStatusCode StatusCode { get; set; }
    public object? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsSuccessStatusCode()
    {
        return ((int)StatusCode >= 200) && ((int)StatusCode <= 299);
    }
}