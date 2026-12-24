namespace Collections;

/// <summary>
/// Central release of static state so a reloaded plugin does not keep its old
/// assembly's cached data alive. Generic caches (one static per closed type)
/// register a clear callback when their type is first used.
/// </summary>
public static class StaticCleanup
{
    private static readonly object gate = new();
    private static readonly List<System.Action> callbacks = new();

    public static void Register(System.Action clear)
    {
        lock (gate)
        {
            callbacks.Add(clear);
        }
    }

    public static void RunAll()
    {
        System.Action[] toRun;
        lock (gate)
        {
            toRun = callbacks.ToArray();
            callbacks.Clear();
        }

        foreach (var clear in toRun)
        {
            Try(clear);
        }

        // Non-generic statics
        Try(Draw3.cache.Clear);
        Try(Draw2.cache.Clear);
        Try(DataOverrides.Clear);
        Try(EventDataGenerator.ClearStatics);
        Try(PaletteWidget.ClearStatics);
        Try(Dev.ClearStatics);
        Try(ObtainedStateScanner.Shutdown);
        Try(TripleTriadNpcStateProvider.Release);
    }

    private static void Try(System.Action action)
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            // Cleanup must never throw out of Dispose
            Services.PluginLog?.Warning($"Static cleanup step failed: {e.Message}");
        }
    }
}
