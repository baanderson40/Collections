using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace Collections;

public class UniversalisClient
{
    public System.Collections.Concurrent.ConcurrentDictionary<uint, MarketplaceItemData> itemToMarketplaceData = new();
    private const string Fields = "listings.pricePerUnit,averagePriceNQ,averagePriceHQ";

    private readonly HttpClient httpClient =
    new(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All })
    {
        Timeout = TimeSpan.FromMilliseconds(10000)
    };

    public void Dispose()
    {
        httpClient.Dispose();
    }
    public async Task populateMarketBoardData(uint itemId, World? homeWorld)
    {
        if (itemToMarketplaceData.ContainsKey(itemId))
        {
            return;
        }
        // Only cache successful lookups so failures can be retried later
        var data = await GetMarketBoardData(itemId, homeWorld).ConfigureAwait(false);
        if (data != null)
        {
            itemToMarketplaceData[itemId] = data;
        }
    }
    public async Task<MarketplaceItemData?> GetMarketBoardData(uint itemId, World? homeWorld)
    {
        if (homeWorld is not { } world)
        {
            return null;
        }

        var worldData = await GetMarketBoardDataInternal(itemId, world.Name.ToString());
        if (worldData == null)
        {
            return null;
        }

        // Data center lookup is optional; keep the world price if it fails
        UniversalisItemData? DCData = null;
        if (world.DataCenter.IsValid)
        {
            DCData = await GetMarketBoardDataInternal(itemId, world.DataCenter.Value.Name.ToString());
        }
        return ParseMarketplaceItemData(worldData, DCData);
    }

    private async Task<UniversalisItemData?> GetMarketBoardDataInternal(uint itemId, string worldDcRegion)
    {
        try
        {
            using var result = await httpClient.GetAsync($"https://universalis.app/api/v2/{worldDcRegion}/{itemId}?Fields={Fields}");

            if (result.StatusCode != HttpStatusCode.OK)
            {
                Dev.Log("Bad HttpStatusCode: " + result.StatusCode.GetEnumName());
                return null;
            }

            await using var responseStream = await result.Content.ReadAsStreamAsync();
            var item = await JsonSerializer.DeserializeAsync<UniversalisItemData>(responseStream);
            if (item == null)
            {
                return null;
            }

            return item;
        }
        catch (Exception e)
        {
            Dev.Log("Caught exception" + e.ToString());
            return null;
        }
    }

    private MarketplaceItemData ParseMarketplaceItemData(UniversalisItemData worldData, UniversalisItemData? DCData)
    {
        return new MarketplaceItemData()
        {
            minPriceWorld = worldData.listings?.FirstOrDefault()?.pricePerUnit,
            minPriceDC = DCData?.listings?.FirstOrDefault()?.pricePerUnit,
            avgPriceWorld = Math.Min(worldData.averagePriceNQ, worldData.averagePriceHQ),
            avgPriceDC = DCData == null ? 0 : Math.Min(DCData.averagePriceNQ, DCData.averagePriceHQ),
        };
    }

    public class MarketplaceItemData
    {
        public double? minPriceWorld;
        public double avgPriceWorld;
        public double? minPriceDC;
        public double avgPriceDC;
    }

    private class UniversalisItemData
    {
        public List<Listing> listings { get; set; }
        public double averagePriceNQ { get; set; }
        public double averagePriceHQ { get; set; }

        public class Listing
        {
            public long pricePerUnit { get; set; }
        }
    }
}
