using ApiStack.Abstractions;
using ApiStack.Providers.Groq;
using Microsoft.AspNetCore.Mvc;

namespace ApiStack.Sample.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroqController : ControllerBase
{
    private readonly IApiProvider _groqProvider;

    public GroqController(GroqService groqProvider)
    {
        _groqProvider = groqProvider;
    }

    [HttpPost("query")]
    public async Task<IActionResult> Query([FromBody] GroqRequest request, CancellationToken cancellationToken)
    {
        var apiRequest = new ApiRequest
        {
            Method = HttpMethod.Post,
            Endpoint = "chat/completions",
            Payload = new { model = request.Model, messages = request.Messages },
            Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
        };

        var response = await _groqProvider.ExecuteAsync(apiRequest, cancellationToken);

        if (!response.IsSuccessStatusCode())
            return StatusCode((int)response.StatusCode, response.ErrorMessage);

        return Ok(response.Data);
    }
}

public class GroqRequest
{
    public string Model { get; set; } = "mixtral-8x7b";
    public object[] Messages { get; set; } = Array.Empty<object>();
}
