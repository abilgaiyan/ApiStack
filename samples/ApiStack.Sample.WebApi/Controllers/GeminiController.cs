using ApiStack.Abstractions;
using ApiStack.Providers.Gemini;
using Microsoft.AspNetCore.Mvc;

namespace ApiStack.Sample.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeminiController : ControllerBase
{
    private readonly IApiProvider _geminiProvider;

    public GeminiController(GeminiService geminiProvider)
    {
        _geminiProvider = geminiProvider;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GeminiRequest request, CancellationToken cancellationToken)
    {
        var apiRequest = new ApiRequest
        {
            Method = HttpMethod.Post,
            Endpoint = $"models/{request.Model}:generateContent",
            Payload = new { contents = request.Contents },
            Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
        };

        var response = await _geminiProvider.ExecuteAsync(apiRequest, cancellationToken);

        if (!response.IsSuccessStatusCode())
            return StatusCode((int)response.StatusCode, response.ErrorMessage);

        return Ok(response.Data);
    }
}

public class GeminiRequest
{
    public string Model { get; set; } = "gemini-pro";
    public object[] Contents { get; set; } = Array.Empty<object>();
}
