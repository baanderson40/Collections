using System.Text.Json;

namespace Collections;

public enum BuyStatus { Pending, Buying, Bought, Partial, Skipped, Failed, Uncertain, Cancelled }

public class BuyEntry
{
    public uint ItemId { get; init; }
    public string Name { get; init; } = "";
    public BuyStatus Status { get; set; } = BuyStatus.Pending;
    public ulong Spent { get; set; }
    public string Message { get; set; } = "";
}

/// <summary>
/// Queues items one at a time through GatherBuddyEvolved's Market Board purchase IPC.
/// GBE runs a single order at a time, so this class owns the queue, the budget, and polling.
/// </summary>
public class MarketboardBuyer : IDisposable
{
    private const string Ns = "GatherBuddyEvolved.MarketboardPurchase.";
    private const int IpcVersion = 1;
    private const long PollMs = 1000;

    public List<BuyEntry> Entries { get; private set; } = [];
    public bool Running { get; private set; }
    public ulong Budget { get; private set; }
    public string Summary { get; private set; } = "";
    public ulong Spent => (ulong)Entries.Sum(e => (long)e.Spent);

    private string session = "";
    private string? activeId;
    private BuyEntry? activeEntry;
    private bool cancelRequested;
    private long nextPoll;

    public MarketboardBuyer()
    {
        Services.Framework.Update += OnUpdate;
    }

    public void Dispose()
    {
        Services.Framework.Update -= OnUpdate;
        if (Running) Cancel();
    }

    /// <summary>One entry per distinct tradeable, unobtained item.</summary>
    public static List<BuyEntry> BuildQueue(IEnumerable<ICollectible> collectibles)
    {
        var seen = new HashSet<uint>();
        var entries = new List<BuyEntry>();
        foreach (var c in collectibles)
        {
            if (c.CollectibleKey is not ItemKey key) continue;
            if (key.GetIsTradeable() != Tradeability.Tradeable) continue;
            if (c.GetIsObtained()) continue;
            var id = key.Input.Item1.RowId;
            if (seen.Add(id)) entries.Add(new BuyEntry { ItemId = id, Name = c.Name });
        }
        return entries;
    }

    /// <summary>Returns an error message, or null when started.</summary>
    public string? Start(List<BuyEntry> entries, ulong budget)
    {
        if (Running) return "A purchase is already running.";
        if (entries.Count == 0) return "Nothing to buy.";
        if (budget == 0) return "Set a budget first.";

        try
        {
            var version = Services.PluginInterface.GetIpcSubscriber<int>(Ns + "Version").InvokeFunc();
            if (version != IpcVersion) return $"Unsupported GatherBuddyEvolved Market Board IPC version {version}.";
        }
        catch (Exception)
        {
            return "GatherBuddyEvolved is not installed or not loaded.";
        }

        Entries = entries;
        Budget = budget;
        session = Guid.NewGuid().ToString("N")[..8];
        activeId = null;
        activeEntry = null;
        cancelRequested = false;
        Summary = "";
        nextPoll = 0;
        Running = true;
        return null;
    }

    public void Cancel()
    {
        if (!Running) return;
        cancelRequested = true;
        if (activeId != null)
        {
            try
            {
                Services.PluginInterface.GetIpcSubscriber<string, string>(Ns + "Cancel").InvokeFunc(activeId);
            }
            catch (Exception e)
            {
                Dev.Log($"GBE cancel failed: {e.Message}");
            }
        }
    }

    private void OnUpdate(IFramework framework)
    {
        if (!Running) return;
        var now = Environment.TickCount64;
        if (now < nextPoll) return;
        nextPoll = now + PollMs;

        try
        {
            Step();
        }
        catch (Exception e)
        {
            if (activeEntry != null)
            {
                activeEntry.Status = BuyStatus.Uncertain;
                activeEntry.Message = "Lost contact with GatherBuddyEvolved; check inventory.";
            }
            Finish($"Stopped: GatherBuddyEvolved IPC error ({e.Message}).");
        }
    }

    private void Step()
    {
        if (activeId != null)
        {
            PollActive();
            return;
        }

        if (cancelRequested)
        {
            CancelRemaining();
            Finish("Cancelled.");
            return;
        }

        var next = Entries.FirstOrDefault(e => e.Status == BuyStatus.Pending);
        if (next == null)
        {
            Finish("Finished.");
            return;
        }

        var remaining = Budget > Spent ? Budget - Spent : 0;
        if (remaining == 0)
        {
            foreach (var e in Entries.Where(e => e.Status == BuyStatus.Pending))
            {
                e.Status = BuyStatus.Skipped;
                e.Message = "Budget used up.";
            }
            Finish("Budget used up.");
            return;
        }

        StartOrder(next, remaining);
    }

    private void StartOrder(BuyEntry entry, ulong remaining)
    {
        var request = JsonSerializer.Serialize(new
        {
            version = IpcVersion,
            caller = "Collections",
            requestId = $"{session}-{entry.ItemId}",
            itemId = entry.ItemId,
            quantity = 1u,
            maximumGil = (uint)Math.Min(remaining, uint.MaxValue),
        });
        var response = Services.PluginInterface.GetIpcSubscriber<string, string>(Ns + "Start").InvokeFunc(request);
        using var doc = JsonDocument.Parse(response);
        var root = doc.RootElement;

        if (root.TryGetProperty("accepted", out var accepted) && accepted.GetBoolean())
        {
            activeId = root.GetProperty("operationId").GetString();
            activeEntry = entry;
            entry.Status = BuyStatus.Buying;
            entry.Message = "Started.";
            return;
        }

        var code = root.TryGetProperty("errorCode", out var c) ? c.GetString() : null;
        var error = root.TryGetProperty("error", out var e) ? e.GetString() : "Request rejected.";
        if (code == "Busy")
        {
            // GBE is running another order; retry on the next poll
            entry.Message = "Waiting for GatherBuddyEvolved to be free...";
            return;
        }

        entry.Status = BuyStatus.Failed;
        entry.Message = error ?? "Request rejected.";
    }

    private void PollActive()
    {
        var entry = activeEntry!;
        var response = Services.PluginInterface.GetIpcSubscriber<string, string>(Ns + "GetResult").InvokeFunc(activeId!);
        using var doc = JsonDocument.Parse(response);
        var root = doc.RootElement;

        if (!root.TryGetProperty("found", out var found) || !found.GetBoolean())
        {
            entry.Status = BuyStatus.Uncertain;
            entry.Message = "GatherBuddyEvolved lost the order; check inventory.";
            ClearActive();
            Finish("Stopped: order status unknown.");
            return;
        }

        if (!root.TryGetProperty("available", out var available) || !available.GetBoolean())
        {
            entry.Message = root.TryGetProperty("phase", out var phase) ? $"{phase.GetString()}..." : "Working...";
            return;
        }

        var result = root.GetProperty("result");
        var outcome = result.TryGetProperty("outcome", out var o) ? o.GetString() : null;
        entry.Spent = result.TryGetProperty("confirmedGil", out var gil) && gil.TryGetUInt64(out var g) ? g : 0;
        entry.Message = result.TryGetProperty("message", out var m) ? m.GetString() ?? "" : "";
        ClearActive();

        switch (outcome?.ToLowerInvariant())
        {
            case "completed":
                entry.Status = BuyStatus.Bought;
                break;
            case "partiallyfulfilled":
                entry.Status = BuyStatus.Partial;
                break;
            case "cancelled":
                entry.Status = BuyStatus.Cancelled;
                break;
            case "uncertain":
                // Do not queue more orders after an uncertain purchase; avoid buying twice
                entry.Status = BuyStatus.Uncertain;
                CancelRemaining();
                Finish("Stopped: a purchase was uncertain. Check your inventory before retrying.");
                return;
            default:
                entry.Status = BuyStatus.Failed;
                break;
        }

        if (cancelRequested)
        {
            CancelRemaining();
            Finish("Cancelled.");
        }
    }

    private void ClearActive()
    {
        activeId = null;
        activeEntry = null;
    }

    private void CancelRemaining()
    {
        foreach (var e in Entries.Where(e => e.Status == BuyStatus.Pending))
        {
            e.Status = BuyStatus.Cancelled;
        }
    }

    private void Finish(string message)
    {
        ClearActive();
        Running = false;
        Summary = $"{message} Spent {Spent:N0} of {Budget:N0} gil.";
    }
}
