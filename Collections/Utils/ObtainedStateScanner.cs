using System.Collections.Concurrent;

namespace Collections;

/// <summary>
/// Updates collectible obtained states on the framework thread, in small batches across ticks.
/// Obtained checks read native game memory (inventory, UI state) which is not safe off the main thread.
/// </summary>
public static class ObtainedStateScanner
{
    private const int BatchSize = 40;
    private static readonly ConcurrentDictionary<object, int> generations = new();
    private static int globalEpoch = 0;
    private static volatile bool disposed = false;

    /// <summary>
    /// Plugin dispose: stop all scans, make queued callbacks exit immediately, and release owner references.
    /// </summary>
    public static void Shutdown()
    {
        disposed = true;
        CancelAll();
        generations.Clear();
    }

    /// <summary>
    /// Starts a scan for <paramref name="owner"/>, superseding any scan still running for it.
    /// <paramref name="onDone"/> runs on the framework thread after the last batch.
    /// </summary>
    public static void Run(object owner, IEnumerable<ICollectible> items, System.Action? onDone = null)
    {
        if (disposed) return;
        var list = items.ToList();
        var generation = generations.AddOrUpdate(owner, 1, (_, g) => g + 1);
        var epoch = globalEpoch;
        Services.Framework.RunOnFrameworkThread(() => Step(owner, list, 0, generation, epoch, onDone));
    }

    public static void Cancel(object owner)
    {
        if (disposed) return;
        generations.AddOrUpdate(owner, 1, (_, g) => g + 1);
    }

    public static void CancelAll() => System.Threading.Interlocked.Increment(ref globalEpoch);

    private static void Step(object owner, List<ICollectible> list, int index, int generation, int epoch, System.Action? onDone)
    {
        if (disposed || epoch != globalEpoch || !generations.TryGetValue(owner, out var current) || current != generation)
            return;

        var end = Math.Min(index + BatchSize, list.Count);
        for (; index < end; index++)
        {
            try
            {
                list[index].UpdateObtainedState();
            }
            catch (Exception e)
            {
                Dev.Log($"UpdateObtainedState failed: {e.Message}");
            }
        }

        if (index >= list.Count)
        {
            onDone?.Invoke();
            return;
        }

        var next = index;
        Services.Framework.RunOnTick(() => Step(owner, list, next, generation, epoch, onDone), delayTicks: 1);
    }
}
