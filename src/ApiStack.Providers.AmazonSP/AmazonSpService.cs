using System.Net.Http.Json;
using ApiStack.Abstractions;
using ApiStack.Core.Models;

namespace ApiStack.Providers.AmazonSP;

public class AmazonSpService : IApiProvider
{
    private readonly HttpClient _httpClient;

    public string Name => "AmazonSP";

    public AmazonSpService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse> ExecuteAsync(ApiRequest request, CancellationToken cancellationToken = default)
    {
        var httpRequest = new HttpRequestMessage(request.Method, request.Endpoint);

        // Add payload if present
        if (request.Payload is not null)
            httpRequest.Content = JsonContent.Create(request.Payload);

        // Add headers if present
        if (request.Headers is not null)
        {
            foreach (var header in request.Headers)
                httpRequest.Headers.Add(header.Key, header.Value);
        }

        var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        var data = await response.Content.ReadAsStringAsync(cancellationToken);

        return new ApiResponse
        {
            StatusCode = response.StatusCode,
            Data = data,
            ErrorMessage = response.IsSuccessStatusCode ? null : data
        };
    }
}
