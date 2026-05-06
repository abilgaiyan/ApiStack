namespace ApiStack.Abstractions;

public interface IApiProvider
{
    string Name { get; }
    Task<ApiResponse> ExecuteAsync(ApiRequest request, CancellationToken cancellationToken = default);
}