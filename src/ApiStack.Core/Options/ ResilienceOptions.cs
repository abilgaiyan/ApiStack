using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiStack.Core.Options;

public class ResilienceOptions
{
    public int MaxRetryAttempts { get; set; } = 3;
    public int DelaySeconds { get; set; } = 2;
    public int TimeoutSeconds { get; set; } = 10;
    public int CircuitBreakerFailureRatio { get; set; } = 50;
    public int CircuitBreakerBreakDurationSeconds { get; set; } = 15;
    public int RateLimitPermitLimit { get; set; } = 5;
    public int RateLimitQueueLimit { get; set; } = 100;
}
