namespace Collections;

public class WishlistTab : IDrawable
{
    private List<ICollectible> collections = new();

    private EventService EventService { get; init; }
    private CollectionWidget CollectionWidget { get; init; }
    public WishlistTab()
    {
        EventService = new EventService();
        CollectionWidget = new CollectionWidget(EventService, false);
        LoadCollectibles();

        EventService.Subscribe<FilterChangeEvent, FilterChangeEventArgs>(OnPublish);
    }

    public void Draw()
    {
        if (collections.Count == 0)
        {
            ImGui.Text("No items in Wish List");
        }
        else
        {
            DrawBuyBar();
            CollectionWidget.Draw(collections, enableFilters: false, enableCollectionHeaders: true);
        }
    }

    private readonly MarketboardBuyer Buyer = new();
    private List<BuyEntry> previewQueue = [];
    private int budgetInput = 100000;
    private string startError = "";

    private void DrawBuyBar()
    {
        if (Buyer.Running)
        {
            ImGui.Text($"Buying from Market Board: {Buyer.Spent:N0} / {Buyer.Budget:N0} gil");
            ImGui.SameLine();
            if (ImGui.Button("Cancel purchase##mbCancel"))
            {
                Buyer.Cancel();
            }
            ImGui.SameLine();
            ImGui.BeginDisabled();
            ImGui.Button("Clear Wish List##wlClear");
            ImGui.EndDisabled();
            DrawBuyProgress();
            return;
        }

        if (ImGui.Button("Buy from Market Board...##mbOpen"))
        {
            previewQueue = MarketboardBuyer.BuildQueue(collections);
            startError = "";
            ImGui.OpenPopup("Buy Wish List##mbConfirm");
        }
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip("Queue tradeable, unobtained Wish List items and buy them with GatherBuddyEvolved.");
        }

        ImGui.SameLine();
        if (ImGui.Button("Clear Wish List##wlClear"))
        {
            ImGui.OpenPopup("Clear Wish List?##wlClearConfirm");
        }
        if (ImGui.BeginPopupModal("Clear Wish List?##wlClearConfirm", ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text($"Remove all {collections.Count} item(s) from your Wish List?");
            ImGui.Spacing();
            if (ImGui.Button("Clear##wlClearYes"))
            {
                ClearWishlist();
                ImGui.CloseCurrentPopup();
            }
            ImGui.SameLine();
            if (ImGui.Button("Keep##wlClearNo"))
            {
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }

        if (Buyer.Entries.Count > 0)
        {
            if (Buyer.Summary != "")
            {
                ImGui.SameLine();
                ImGui.TextUnformatted(Buyer.Summary);
            }
            DrawBuyProgress();
        }

        if (ImGui.BeginPopupModal("Buy Wish List##mbConfirm", ImGuiWindowFlags.AlwaysAutoResize))
        {
            if (previewQueue.Count == 0)
            {
                ImGui.Text("No tradeable, unobtained items in your Wish List.");
            }
            else
            {
                ImGui.Text($"{previewQueue.Count} item(s) will be bought one at a time via GatherBuddyEvolved:");
                foreach (var entry in previewQueue)
                {
                    ImGui.BulletText(entry.Name);
                }
                ImGui.Spacing();
                ImGui.SetNextItemWidth(150);
                ImGui.InputInt("Total budget (gil)##mbBudget", ref budgetInput, 0, 0);
                ImGui.TextDisabled("Each purchase is capped by the remaining budget.\nGatherBuddyEvolved may travel between worlds to buy.");
            }

            if (startError != "")
            {
                ImGui.TextColored(new Vector4(1f, 0.4f, 0.4f, 1f), startError);
            }

            ImGui.Spacing();
            if (previewQueue.Count > 0 && ImGui.Button("Start purchase##mbStart"))
            {
                var error = Buyer.Start(previewQueue, (ulong)Math.Max(budgetInput, 0));
                if (error == null)
                {
                    ImGui.CloseCurrentPopup();
                }
                else
                {
                    startError = error;
                }
            }
            ImGui.SameLine();
            if (ImGui.Button("Close##mbClose"))
            {
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }
    }

    private void DrawBuyProgress()
    {
        var height = Math.Min(Buyer.Entries.Count, 6) * ImGui.GetTextLineHeightWithSpacing() + 4;
        if (ImGui.BeginChild("mbProgress", new Vector2(0, height), true))
        {
            foreach (var e in Buyer.Entries)
            {
                var spent = e.Spent > 0 ? $" ({e.Spent:N0} gil)" : "";
                var message = e.Message != "" ? $" - {e.Message}" : "";
                ImGui.TextUnformatted($"{e.Name}: {e.Status}{spent}{message}");
            }
        }
        ImGui.EndChild();
    }

    private void ClearWishlist()
    {
        Services.Configuration.Wishlist.Clear();
        Services.Configuration.WishListed.Clear();
        Services.Configuration.Save();
        LoadCollectibles();
    }

    private void LoadCollectibles()
    {
        collections = Services.DataProvider.GetCollections().Values.Aggregate((full, c) => [..full, ..c]).Where(c => c.IsWishlist()).ToList();
    }

    public void OnPublish(FilterChangeEventArgs args)
    {
        LoadCollectibles();
    }

    public void OnOpen()
    {
        Dev.Log();
        LoadCollectibles();
        // Obtained state is used to skip items you already own when buying
        ObtainedStateScanner.Run(this, collections);
    }

    public void OnClose()
    {
        ObtainedStateScanner.Cancel(this);
    }

    public void Dispose()
    {
        Buyer.Dispose();
    }
}
