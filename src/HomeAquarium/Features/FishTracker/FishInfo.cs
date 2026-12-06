using System.Collections.Generic;
using StardewValley.ItemTypeDefinitions;

namespace HomeAquarium.Features.FishTracker
{
    /// <summary>Everything the fish tracker shows about one fish. Built fresh each time the menu opens.</summary>
    internal sealed class FishInfo
    {
        public FishInfo(string qualifiedId, ParsedItemData item)
        {
            this.QualifiedId = qualifiedId;
            this.Item = item;
        }

        public string QualifiedId { get; }
        public ParsedItemData Item { get; }
        public string Name => this.Item.DisplayName;

        // Progress (current player)
        public bool Caught { get; set; }
        public int TimesCaught { get; set; }
        public int BiggestSize { get; set; }
        public bool InTank { get; set; }
        public bool Legendary { get; set; }
        /// <summary>False for fish the Collections tab excludes (Qi's Extended Family legendaries): shown, but not in "Caught X of Y".</summary>
        public bool CountsForCollection { get; set; } = true;

        // From Data/Fish. Null means "this fish has no Data/Fish entry" (some modded fish).
        public bool HasFishData { get; set; }
        public bool IsTrapFish { get; set; }
        /// <summary>Crab pot water type: "ocean" or "freshwater".</summary>
        public string? TrapWater { get; set; }
        public int Difficulty { get; set; }
        public string? Behavior { get; set; }
        public int MinFishingLevel { get; set; }
        /// <summary>Lowercase season names (spring, summer, fall, winter). Empty = unknown.</summary>
        public List<string> Seasons { get; } = new();
        /// <summary>"sunny", "rainy" or "both".</summary>
        public string? Weather { get; set; }
        /// <summary>Time ranges as (start, end) in 24h game time, e.g. (600, 1900).</summary>
        public List<(int Start, int End)> Times { get; } = new();

        /// <summary>Human-readable places, e.g. "Cindersap Forest (River) — fall, winter".</summary>
        public List<string> Locations { get; } = new();
        /// <summary>True if any location is on Ginger Island, where it's always summer.</summary>
        public bool OnIsland { get; set; }

        /// <summary>Rough "can I catch it today" check: season and weather only, not time, location or special conditions.</summary>
        public bool CatchableToday { get; set; }
    }
}
