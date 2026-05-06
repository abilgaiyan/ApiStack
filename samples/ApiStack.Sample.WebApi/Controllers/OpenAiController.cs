using ApiStack.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ApiStack.Sample.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OpenAiController : ControllerBase
{
    private readonly IApiProvider _openAiProvider;

    public OpenAiController(IApiProvider openAiProvider)
    {
        _openAiProvider = openAiProvider;
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        var apiRequest = new ApiRequest
        {
            Method = HttpMethod.Post,
            Endpoint = "chat/completions",
            Payload = new
            {
                model = request.Model,
                messages = request.Messages
            },
            Headers = new Dictionary<string, string>
            {
                { "Content-Type", "application/json" }
            }
        };

        var response = await _openAiProvider.ExecuteAsync(apiRequest, cancellationToken);

        if (!response.IsSuccessStatusCode())
            return StatusCode((int)response.StatusCode, response.ErrorMessage);

        return Ok(response.Data);
    }
}

public class ChatRequest
{
    public string Model { get; set; } = "gpt-4";
    public object[] Messages { get; set; } = Array.Empty<object>();
}
