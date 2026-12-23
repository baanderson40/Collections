
using System.Collections.Immutable;

namespace Collections;

public class FullCollectionTab : IDrawable
{
    const int ContentFiltersWidth = 17;

    private ContentFiltersWidget ContentFiltersWidget { get; init; }
    private CollectionWidget CollectionWidget { get; init; }
    private EventService EventService { get; init; }
    private decimal? patchSelected = null;
    Dictionary<decimal, string> patches = new Dictionary<decimal, string>{};
    public FullCollectionTab()
    {
        EventService = new EventService();
        filteredCollection = LoadInitialCollection();
        try
        {
            var mini = Services.DataProvider.GetCollection<MinionCollectible>();
            CollectionWidget = new CollectionWidget(EventService, false, mini.FirstOrDefault()?.GetSortOptions(), mini.FirstOrDefault()?.GetFilterOptions()) { ShowMarketBoardOption = true };
        }
        // only happens if collection has no items
        catch (ArgumentNullException)
        {
            Dev.Log($"Tried to find sort options for base collection that has no items, falling back to no sort options...");
            CollectionWidget = new CollectionWidget(EventService, false) { ShowMarketBoardOption = true };
        }
        ContentFiltersWidget = new ContentFiltersWidget(EventService, 1, filteredCollection);
        EventService.Subscribe<FilterChangeEvent, FilterChangeEventArgs>(OnPublish);
        ApplyFilters();
    }

    public void Draw()
    {
        var textBaseWidth = ImGui.CalcTextSize("A").X;
        // Filters
        ImGui.BeginGroup();
        ImGui.SetNextItemWidth(textBaseWidth * ContentFiltersWidth);
        if (ImGui.BeginCombo($"##filterByPatchDropdown", patchSelected == null ? "Select Patch" : patches[patchSelected.Value], ImGuiComboFlags.HeightRegular))
        {
            if (ImGui.RadioButton("View All Items", patchSelected == null))
            {
                patchSelected = null;
                ApplyFilters();
            }
            foreach (var (patch, displayName) in patches)
            {
                bool selected = patchSelected == patch;
                if (ImGui.RadioButton(displayName, selected))
                {
                    patchSelected = patch;
                    ApplyFilters();
                }
            }
            ImGui.EndCombo();
        }
        if (ImGui.BeginTable("filters-widget", 1, ImGuiTableFlags.Borders | ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.NoHostExtendX))
        {
            ImGui.TableSetupColumn("Content Filters", ImGuiTableColumnFlags.None, textBaseWidth * ContentFiltersWidth);
            ImGui.TableHeadersRow();

            ImGui.TableNextRow(ImGuiTableRowFlags.None, UiHelper.GetLengthToBottomOfWindow());
            ImGui.TableNextColumn();
            ContentFiltersWidget.Draw();
            ImGui.EndTable();
        }
        ImGui.EndGroup();

        // Glam collection
        ImGui.SameLine();
        ImGui.BeginChild("collection");
        // Draw collections
        DrawCollections();
        ImGui.EndChild();
    }

    public void DrawCollections()
    {
        CollectionWidget.Draw(filteredCollection, enableFilters: true);
    }

    public void OnPublish(FilterChangeEventArgs args)
    {
        ApplyFilters();
    }

    private List<ICollectible> filteredCollection { get; set; }
    private void ApplyFilters()
    {
        // Not going to store 2 lists. Just pull new one on change.
        var contentFilters = ContentFiltersWidget.Filters.Where(d => d.Value).Select(d => d.Key);
        filteredCollection = CollectionWidget.PageSortOption.SortCollection(LoadInitialCollection())
            .Where(c => c.CollectibleKey is not null)
            .Where(c => ContentFiltersWidget.PassesContentFilters(c, CollectionWidget.IncludeMarketBoard))
            .Where(c => (patchSelected == null) || (c.PatchAdded == (decimal)patchSelected))
            .Where(c => !CollectionWidget.IsFiltered(c))
            .ToList();
    }

    private List<ICollectible> LoadInitialCollection()
    {
        return Services.DataProvider.GetCollections().Values.Aggregate((full, current) => [.. full, .. current]);
    }

    public void OnOpen()
    {
        Dev.Log();

        var all = LoadInitialCollection();
        ObtainedStateScanner.Run(this, all);

        // Patch list only reads managed data; build it off-thread, then swap in the finished dictionary.
        Task.Run(() =>
        {
            var built = new Dictionary<decimal, string>();
            foreach (var collectible in all)
            {
                built[collectible.PatchAdded] = collectible.GetDisplayPatch();
            }
            patches = built.OrderByDescending(p => p.Key).ToDictionary();
        });
    }

    public void OnClose()
    {
        ObtainedStateScanner.Cancel(this);
    }

    public void Dispose()
    {
    }
}

