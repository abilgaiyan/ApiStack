using ApiStack.Abstractions;
using ApiStack.Core.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Http.Resilience;
using Polly;                              // transitive via M.E.Http.Resilience — for DelayBackoffType
using System.Threading.RateLimiting;     // built into .NET 8+ BCL — for SlidingWindowRateLimiter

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
            .AddResilienceHandler(pipelineName, (builder, ctx) =>
            {
                var options = ctx.ServiceProvider
                    .GetRequiredService<IOptions<ResilienceOptions>>().Value;

                // Retry
                builder.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = options.MaxRetryAttempts,
                    Delay             = TimeSpan.FromSeconds(options.DelaySeconds),
                    BackoffType       = DelayBackoffType.Exponential,
                    UseJitter         = true,
                });

                // Timeout
                builder.AddTimeout(TimeSpan.FromSeconds(options.TimeoutSeconds));

                // Circuit Breaker
                builder.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    FailureRatio      = options.CircuitBreakerFailureRatio / 100.0,
                    SamplingDuration  = TimeSpan.FromSeconds(30),
                    MinimumThroughput = 10,
                    BreakDuration     = TimeSpan.FromSeconds(options.CircuitBreakerBreakDurationSeconds)
                });

                // Rate Limiter — System.Threading.RateLimiting is in the BCL (no extra package)
               builder.AddRateLimiter(new HttpRateLimiterStrategyOptions
                {
                    RateLimiter = args => new SlidingWindowRateLimiter(
                        new SlidingWindowRateLimiterOptions
                        {
                            PermitLimit       = options.RateLimitPermitLimit,
                            QueueLimit        = options.RateLimitQueueLimit,
                            Window            = TimeSpan.FromSeconds(1),
                            SegmentsPerWindow = 1,
                        }).AcquireAsync(cancellationToken: args.Context.CancellationToken)
                });
            });

        return services;
    }
}