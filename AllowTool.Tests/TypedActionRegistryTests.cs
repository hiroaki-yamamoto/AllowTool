using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class TypedActionRegistryTests
  {
    private sealed class DummyToolA { }
    private sealed class DummyToolB { }

    [Fact]
    public async Task RegisterAndRead_IsThreadSafeUnderConcurrency()
    {
      var registry = new TypedActionRegistry<int>();
      const int workerCount = 8;
      const int itemsPerWorker = 100;

      var tasks = new List<Task>(workerCount);
      for (int w = 0; w < workerCount; w++)
      {
        int workerId = w;
        tasks.Add(Task.Run(() =>
        {
          for (int i = 0; i < itemsPerWorker; i++)
          {
            Type target = (i % 2 == 0) ? typeof(DummyToolA) : typeof(DummyToolB);
            registry.Register(target, workerId * itemsPerWorker + i);
            _ = registry.GetActions(target);
            _ = registry.HasActions(target);
          }
        }));
      }

      await Task.WhenAll(tasks);

      IReadOnlyList<int> actionsA = registry.GetActions(typeof(DummyToolA));
      IReadOnlyList<int> actionsB = registry.GetActions(typeof(DummyToolB));
      Assert.Equal(workerCount * (itemsPerWorker / 2), actionsA.Count);
      Assert.Equal(workerCount * (itemsPerWorker / 2), actionsB.Count);
      Assert.Empty(registry.GetActions(typeof(string)));
      Assert.False(registry.HasActions(null));
    }
  }
}
