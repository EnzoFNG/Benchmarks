using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;
using ValueTaskVsTask.Dependencies;
using ValueTaskVsTask.Utils;

namespace ValueTaskVsTask;

[MemoryDiagnoser]
[GcForce]
[Config(typeof(Config))]
public class ValueTaskVsTask
{
    private class Config : ManualConfig
    {
        public Config()
        {
            AddColumn(StatisticColumn.OperationsPerSecond);
        }
    }

    private readonly MemoryCache cache = new(new MemoryCacheOptions());
    private readonly UserRepository userRepository = new();

    [GlobalSetup]
    public void Setup()
    {
        cache.Set(1, new User { Id = 1, Name = "Godoy" });
    }

    [Benchmark(Baseline = true)]
    public async Task<User> WithTask()
    {
        if (cache.TryGetValue(1, out User u)) return u;
        return await userRepository.GetByIdAsync(1);
    }

    [Benchmark]
    public ValueTask<User> WithValueTask()
    {
        if (cache.TryGetValue(1, out User u))
            return new ValueTask<User>(u);

        return new ValueTask<User>(userRepository.GetByIdAsync(1));
    }
}