namespace Collections;

public class DataOverrides
{
    // Releases the lookup tables (several are keyed by this assembly's Type objects) on plugin dispose
    public static void Clear()
    {
        collectibleIdToUnlockAchievementId.Clear();
        collectibleIdToUnlockQuestId.Clear();
        collectibleIdToUnlockMisc.Clear();
        collectibleIdToFeastReward.Clear();
        collectibleIdToUnlockInstanceId.Clear();
        collectibleIdToPatchAdded.Clear();
        IgnoreBardingId.Clear();
        IgnoreEmoteId.Clear();
        IgnoreMinionId.Clear();
        IgnoreFashionAccessoryId.Clear();
        IgnoreMogStationId.Clear();
        IgnoreSpecialShopId.Clear();
        IgnoreGilShopId.Clear();
        SpecialShopToNpcBase.Clear();
        GilShopToNpcBase.Clear();
        NpcBaseIdToLocation.Clear();
    }

    public static readonly Dictionary<Type, Dictionary<uint, uint>> collectibleIdToUnlockAchievementId = new()
    {
        {typeof(Emote), new Dictionary<uint, uint>() {
            {373, 1966}, // Squats, Push Ups, Sit Ups, Breath Control
        }},
    };

    public static readonly Dictionary<Type, Dictionary<uint, uint>> collectibleIdToUnlockQuestId = new()
    {
        {typeof(Mount), new Dictionary<uint, uint>() {
            {50, 67204}, // Midgarsormr
        }},
        {typeof(Emote), new Dictionary<uint, uint>() {
            {340, 68020}, // Water Flip (151)
            {229, 67114}, // Embrace (113)
        }},
        {typeof(CharaMakeCustomize), new Dictionary<uint, uint>() {
            {228 , 67114}, // Ceremony hairstyle (23)
        }},
        {typeof(BuddyEquip), new Dictionary<uint, uint>() {
            {1, 66237}, // Lominsan Saddle
            {5, 66236}, // Gridanian Saddle
            {9, 66238}, // Ul'dahn Saddle
        }},
    };

    public static readonly Dictionary<Type, Dictionary<uint, string>> collectibleIdToUnlockMisc = new()
    {
        {typeof(BuddyEquip), new Dictionary<uint, string>() {
            {13, "Reach max Attacker rank with your Chocobo Companion"}, // Paladin Barding
            {14, "Reach max Attacker rank with your Chocobo Companion"}, // Dragoon Barding
            {15, "Reach max Defender rank with your Chocobo Companion"}, // White Mage Barding
        }},
        {typeof(BannerCondition), new Dictionary<uint, string>() {
            {154, "Obtained via using the FINAL FANTASY XIV Companion App"}, // Companion App
            {155, "Obtained via logging in to the FINAL FANTASY XIV Companion App while subscribed to a premium service plan"},
            {347, "Obtained with the Performance ability."}, // Sheet Music Portrait
        }},
    };

    public static readonly Dictionary<Type, Dictionary<uint, (uint, int)>> collectibleIdToFeastReward = new()
    {
        // yeesh, these are a PAIN.
    };

    public static readonly Dictionary<Type, Dictionary<uint, uint>> collectibleIdToUnlockInstanceId = new()
    {
        {typeof(Companion), new Dictionary<uint, uint>() {
            {119 , 32}, // Midgarsormr
        }},
    };

    public static readonly Dictionary<Type, Dictionary<uint, decimal>> collectibleIdToPatchAdded = new()
    {
        {typeof(Mount), new Dictionary<uint, decimal>() {
            {50, 2.5m}, // Midgarsormr
        }},
        {typeof(BuddyEquip), new Dictionary<uint, decimal>() {
            {1, 2.0m}, // Lominsan Saddle
            {5, 2.0m}, // Gridanian Saddle
            {9, 2.0m}, // Uldah Saddle
        }},
        {typeof(CharaMakeCustomize), new Dictionary<uint, decimal>() {
            {228, 2.4m}, // Eternal Bonding
        }},
        // willing to do this now that they added actual patch data for new emotes
        {typeof(Emote), new Dictionary<uint, decimal>() {
            {23, 2.0m}, // Garlean Salute
            {24, 2.1m}, // Throw
            {27, 2.2m}, // Step Dance
            {28, 2.2m}, // Harvest Dance
            {29, 2.2m}, // Ball Dance
            {30, 2.2m}, // Manderville Dance 
            {229, 2.3m}, // Embrace
            {244, 2.5m}, // Most Gentlemanly
            {283, 3.1m}, // Sundrop Dance
            {305, 3.2m}, // Battle Stance
            {306, 3.2m}, // Victory
            {318, 3.3m}, // Hauchefant
            {67862, 3.3m}, // Moogle Dance
            {334, 3.5m}, // Spectacles
            {332, 3.5m}, // Moonlift Dance
            {340, 4.0m}, // Water Flip
            {68016, 4.0m}, // Eastern Bow
            {68498, 4.1m}, // Box
            {68558, 4.2m}, // Greeting
            {68612, 4.3m}, // Ponder
            {68684, 4.4m}, // Endure
            {68688, 4.4m}, // Hum 
            {68700, 4.5m}, // Gratuity
            {68704, 4.5m}, // Manderville Mambo
            {69095, 5.0m}, // Lali-Ho
        }},
        // Hate this even more, but even if we did have quest patch data, we still have to manually override these particular ones
        {typeof(BannerCondition), new Dictionary<uint, decimal>() {
            // Simple Backgrounds
            {703, 7.0m}, // Viper
            {704, 7.0m}, // Pictomancer
            // Ultimates, ideally we don't hardcode these.
            {434, 6.31m}, // TOP
            {872, 7.11m}, // FRU 
        }}
    };

    public static readonly List<uint> IgnoreBardingId = new()
    {
        0, // Leather Barding
    };

    public static readonly List<uint> IgnoreEmoteId = new()
    {
        // Removed
        51, // Stand up
        53, // Stand up
        86, // Snowball
        87, // Snowball
    };

    public static readonly List<uint> IgnoreMinionId = new()
    {
        // 3 variants of Minion of Light
        68,
        69,
        70,

        // 3 variants of Wind up Leader
        72,
        73,
        74,
    };

    public static readonly List<uint> IgnoreFashionAccessoryId = new()
    {
        22, // False Spectacles
        25, // False Shaded Spectacles
        26, // False Classic Spectacles
        32, // Rose-Colored Spectacles
    };

    public static readonly List<uint> IgnoreMogStationId = new()
    {
        12995, // Silver chocobo feather
    };

    public static readonly List<uint> IgnoreSpecialShopId = new()
    {
        // 6.2 Tomestones
        1770437, // Allagan tomestones of Astronomy (DoW)
        1770438, // Allagan tomestones of Astronomy (DoM)
        1770446, // Allagan Tomestones of Astronomy Exchange (Weapons)

        // 6.0 Tomestones
        1770434, // Allagan Tomestones of Aphorism (DoW)
        1770435, // Allagan Tomestones of Aphorism (DoM)

        // 4.4 Tomestones
        1770306, // Scaevan Gear Augmentation (ILazyRow 400 DoW)
        1770307, // Scaevan Gear Augmentation (ILazyRow 400 DoM)

        // 3.4 Redundant Shop
        1770304, // Shire Gear Augmentation (IL 270 DoW)
        1770305, // Shire Gear Augmentation (IL 270 DoM)

        // Crafting Shops (doesn't exist)
        1770263, // Crafter Gear (IL 220-230)
        1770311, // White Gatherers' Scrip Exchange (Lv. 80 Gear) III
        1770271, // Gatherer Gear (IL 220-230)
        1770310, // White Crafters' Scrip Exchange (Lv. 80 Gear) III

        // Hellbound weapons (PvP) - duplicate Wolf Collar
        1769812,

        // Events
        1769486, // 2014/2018 Valentine NPC
        1769487, // 2014/2018 Valentine NPC
        1769485, // Starlight Event NPC
        1769483, // Moonfire Fair
        1769663, // Hatching-tide (2016)
    };

    public static readonly List<uint> IgnoreGilShopId = new()
    {
        // Events TODO mark these as event items
        262423, // red uma shonin
        262468, // Moonfire Faire
        262469, // Moonfire Faire
        262489, // Heavensturn
        262587, // Valentione's Day (2016)
        262585, // Starlight Celebration (2015)

        // Redundant / non existant
        262701,
        262510,
        262623,
        262154,
        262161,
        262167,

    };

    public static readonly Dictionary<uint, uint> SpecialShopToNpcBase = new()
    {
        // Disreputable Priest (PvP Makai)
        { 1769743, 1018655 },
        { 1769744, 1018655 },
        { 1770537, 1018655 },

        // Eureka - Gerolt
        {1769820, 1025047 },
        {1769821, 1025047 },
        {1769822, 1025047 },
        {1769823, 1025047 },
        {1769824, 1025047 },
        {1769825, 1025047 },
        {1769826, 1025047 },
        {1769827, 1025047 },
        {1769828, 1025047 },
        {1769829, 1025047 },
        {1769830, 1025047 },
        {1769831, 1025047 },
        {1769832, 1025047 },
        {1769833, 1025047 },
        {1769834, 1025047 },

        // Eureka - Expedition Artisan (Hydatos)
        {1769928, 1026496 },
        {1769934, 1026496 },
        {1769935, 1026496 },

        // Faux
        {1770282, 1033921 },

        // Really unsure how they relate, but CustomTalk#721479 and CustomTalk#721480 
        // has all the IDs for Bicolor Gem NPCs in Shadowbringers, and the rest are in order from the starting shop.
        // Endwalker+ uses FateShop sheet for their system. If they ever go back and change ShB to use the FateShop,
        // should automatically update.
        {1769957, 1027385},
        {1769958, 1027497},
        {1769959, 1027892},
        {1769960, 1027665},
        {1769961, 1027709},
        {1769962, 1027766},
        {1769963, 1027998},
        {1769964, 1027538},

        // Sajareen - Bicolor gems
        {1770471, 1037304 },

        // Gadfrid - Bicolor gems
        {1770470 ,1037055 },

        // Island - Horrendous Hoarder
        {1770659, 1043463 },

        // Commendation Quartermaster (PvP)
        {1770684 ,1043099 },
    };

    public static readonly Dictionary<uint, List<uint>> GilShopToNpcBase = new()
    {
        // Interchangeable Gil shops
        // Geraint Gridania
        {1000217, new List<uint>(){ 262204, 262716, 262717, 262718, 262719, 262404, 262194, 262184, 262720, 262721, 262722, 262723, 262724 } },
        // Faezghim Limsa Lominsa
        {1001205, new List<uint>(){ 262715, 262406 } },
        // Jelous Juggernaut Uldah
        {1001970, new List<uint>(){ 262407 } },

        // Admiranda Gridania (interchangeable with limsa/uldah)
        {1000218, new List<uint>(){ 262725, 262726, 262727, 262728, 262729, 262730, 262731, 262732, 262733, 262734} },

        // Domitien Gridania (interchangeable with limsa/uldah)
        {1000215, new List<uint>(){ 262700, 262726, 262727, 262728, 262729, 262730, 262731, 262732, 262733, 262734} },
        
        // Calamity Salvager (1 out of 3)
        {1006004, new List<uint>(){ 262443, 262444, 262445, 262449, 262450 } },

        // Norlaise
        {1011204, new List<uint>(){ 262741, 262742, 262743, 262744, 262745, 262746, 262747, 262749 } },

        // Drake relic replicas
        {1008945, new List<uint>(){ 262497, 262498, 262499, 262500, 262501, 262502, 262503, 262504, 262505, 262506, 262507 } },

    };

    public static readonly Dictionary<uint, (uint territoryId, double X, double Y)> NpcBaseIdToLocation = new()
    {
        // Cihanti
        {1037301, (963, 10.85, 10.43) }, //radz at han

        // Nesvaaz
        {1037302, (963, 10.5, 10.12) }, //radz at han

        // Rashti
        {1037305, (963, 10.9, 9.89) }, // radz at han

        // Wilmetta
        {1037312, (963, 10.5, 7.5) },// radz at han

        // Khaldeen
        {1037300, (963, 10.9, 10.5) }, // radz at han

        // junkmonger
        {1037636, (957, 10.3, 23.3) }, // thavnir

        // junkmonger
        //{1037725, (958, 31.3, 17.5) }, // garlemald

        // disreputable priest
        //{1018655, (250, 5, 5) }, // wolves den

        // Limbeth
        {1027566, (820, 11.7, 11) }, // Eulmore - the buttress

        // Y'sohnjin
        {1037049, (962, 12.1, 9.7) }, // Old sharlayan

        // Cwengyth
        {1037050, (962, 12.3, 9.7) }, // Old sharlayan

        // Mylenie
        {1039555, (956, 8, 28) }, // Labyrinthos
    };
}

