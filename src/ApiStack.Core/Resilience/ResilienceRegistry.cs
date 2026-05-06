using System.Collections.Concurrent;

namespace ApiStack.Core.Resilience;

public class ResilienceRegistry
{
    private readonly ConcurrentDictionary<string, object> _pipelines = new();

    public void Register(string name, object pipeline) => _pipelines[name] = pipeline;

    public object? Get(string name) =>
        _pipelines.TryGetValue(name, out var pipeline) ? pipeline : null;
}
