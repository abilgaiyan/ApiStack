using ApiStack.Abstractions;
using ApiStack.Providers.AmazonSP;
using Microsoft.AspNetCore.Mvc;

namespace ApiStack.Sample.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmazonSpController : ControllerBase
{
    private readonly IApiProvider _amazonSpProvider;

    public AmazonSpController(AmazonSpService amazonSpProvider)
    {
        _amazonSpProvider = amazonSpProvider;
    }

    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders(CancellationToken cancellationToken)
    {
        var apiRequest = new ApiRequest
        {
            Method = HttpMethod.Get,
            Endpoint = "orders/v0/orders",
            Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
        };

        var response = await _amazonSpProvider.ExecuteAsync(apiRequest, cancellationToken);

        if (!response.IsSuccessStatusCode())
            return StatusCode((int)response.StatusCode, response.ErrorMessage);

        return Ok(response.Data);
    }

    [HttpGet("inventory")]
    public async Task<IActionResult> GetInventory(CancellationToken cancellationToken)
    {
        var apiRequest = new ApiRequest
        {
            Method = HttpMethod.Get,
            Endpoint = "fba/inventory/v1/summaries",
            Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
        };

        var response = await _amazonSpProvider.ExecuteAsync(apiRequest, cancellationToken);

        if (!response.IsSuccessStatusCode())
            return StatusCode((int)response.StatusCode, response.ErrorMessage);

        return Ok(response.Data);
    }
}
