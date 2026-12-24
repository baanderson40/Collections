using Dalamud.Plugin;

namespace Collections;

public sealed class Plugin : IDalamudPlugin
{
    public string Name => "Collections";
    public string NameSpace => "Collections";

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        pluginInterface.Create<Services>(this);
    }

    public void Dispose()
    {
        // 1. Stop scheduled work first so no queued callback runs plugin code after this point
        ObtainedStateScanner.Shutdown();

        try
        {
            // 2. Detach events, commands, windows, listeners; dispose clients
            Services.Dispose();
        }
        finally
        {
            // 3. Release static caches, then every static service reference
            StaticCleanup.RunAll();
            Services.Release();
        }
    }
}
