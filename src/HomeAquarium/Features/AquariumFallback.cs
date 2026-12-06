using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Objects;

namespace HomeAquarium.Features
{
    /// <summary>
    /// F03: vanilla tanks only accept fish that have a Data/AquariumFish entry (checked in
    /// FishTankFurniture.CanBeDeposited). Many modded fish don't add one, so we give every fish
    /// without an entry a generic swimming sprite. Mods that DO add an entry are never overridden.
    /// </summary>
    internal sealed class AquariumFallback
    {
        /// <summary>Generic tank sprite and movement: the vanilla Carp's (LooseSprites/AquariumFish index 11, normal swimming).</summary>
        private const string DefaultEntry = "11/fish";

        private readonly IModHelper helper;
        private readonly IMonitor monitor;

        public AquariumFallback(IModHelper helper, IMonitor monitor)
        {
            this.helper = helper;
            this.monitor = monitor;
            helper.Events.Content.AssetRequested += this.OnAssetRequested;
            helper.Events.Content.AssetsInvalidated += this.OnAssetsInvalidated;
        }

        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            if (!e.NameWithoutLocale.IsEquivalentTo("Data/AquariumFish"))
                return;

            // Late, so other mods' own aquarium entries are already in place.
            e.Edit(asset =>
            {
                IDictionary<string, string> aquarium = asset.AsDictionary<string, string>().Data;
                var objects = Game1.content.Load<Dictionary<string, ObjectData>>("Data/Objects");
                var added = new List<string>();
                foreach ((string id, ObjectData data) in objects)
                {
                    if (data.Type == "Fish" && data.Category == Object.FishCategory && !aquarium.ContainsKey(id))
                    {
                        aquarium[id] = DefaultEntry;
                        added.Add(id);
                    }
                }
                if (added.Count > 0)
                    this.monitor.Log($"Gave a default tank sprite to {added.Count} fish without aquarium data: {string.Join(", ", added.Take(20))}{(added.Count > 20 ? ", …" : "")}", LogLevel.Trace);
            }, AssetEditPriority.Late);
        }

        private void OnAssetsInvalidated(object? sender, AssetsInvalidatedEventArgs e)
        {
            // New or changed fish (e.g. a content pack reload) → rebuild the fallback entries.
            if (e.NamesWithoutLocale.Any(name => name.IsEquivalentTo("Data/Objects")))
                this.helper.GameContent.InvalidateCache("Data/AquariumFish");
        }
    }
}
