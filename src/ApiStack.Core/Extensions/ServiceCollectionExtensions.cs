using Microsoft.Extensions.Options; 
using Microsoft.Extensions.DependencyInjection;
using ApiStack.Abstractions;
using ApiStack.Core.Options;


namespace ApiStack.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiProvider<TProvider>(
        this IServiceCollection services,
        Action<HttpClient> configureClient,
        string pipelineName)
        where TProvider : class, IApiProvider
    {
        services.AddHttpClient<TProvider>(configureClient)
            .AddResilienceHandler(pipelineName, (pipeline, sp) =>
            {
                var options = sp.GetRequiredService<IOptions<ResilienceOptions>>().Value;
                pipeline.AddRetry(new RetryStrategyOptions
                {
                    MaxRetryAttempts = options.MaxRetryAttempts,
                    Delay = TimeSpan.FromSeconds(options.DelaySeconds),
                    BackoffType = DelayBackoffType.Exponential
                });
                pipeline.AddTimeout(TimeSpan.FromSeconds(options.TimeoutSeconds));
                pipeline.AddCircuitBreaker(new CircuitBreakerStrategyOptions
                {
                    FailureRatio = options.CircuitBreakerFailureRatio / 100.0,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    MinimumThroughput = 10,
                    BreakDuration = TimeSpan.FromSeconds(options.CircuitBreakerBreakDurationSeconds)
                });
            });

        return services;
    }
}
