using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using StardewModdingAPI;
using StardewValley;
using StardewValley.GameData.Locations;
using StardewValley.GameData.Objects;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Objects;
using StardewValley.TokenizableStrings;

namespace HomeAquarium.Features.FishTracker
{
    /// <summary>
    /// Reads the game's own data at runtime (Data/Objects, Data/Fish, Data/Locations), so fish added by
    /// other mods show up automatically, as far as those mods fill in the data.
    /// </summary>
    internal static class FishDataBuilder
    {
        /// <summary>Location keys that aren't real fishing spots for the player.</summary>
        private static readonly HashSet<string> SkipLocations = new(StringComparer.OrdinalIgnoreCase) { "Default", "Temp", "fishingGame" };

        public static List<FishInfo> Build(ITranslationHelper i18n)
        {
            var objects = Game1.objectData;
            Dictionary<string, string> fishData = DataLoader.Fish(Game1.content);
            Dictionary<string, LocationData> locations = DataLoader.Locations(Game1.content);
            HashSet<string> inTanks = FindFishInTanks();
            string season = Game1.currentSeason;
            bool raining = Game1.isRaining || Game1.isLightning;
            string currentFarmKey = "Farm_" + Game1.GetFarmTypeKey();
            bool familyQuestActive = Game1.player.team.SpecialOrderRuleActive("LEGENDARY_FAMILY");

            // Pass 1: every directly-listed fish per location, so LOCATION_FISH entries can borrow them in pass 2.
            var spots = new Dictionary<string, List<Spot>>(StringComparer.OrdinalIgnoreCase);
            var borrowed = new List<(string LocKey, string LocName, string FromKey, bool IgnoreRules)>();
            foreach ((string locKey, LocationData loc) in locations)
            {
                if (SkipLocations.Contains(locKey) || loc.Fish is null)
                    continue;

                string locName = ParseName(loc.DisplayName) ?? SpaceOut(locKey);
                var list = spots[locKey] = new List<Spot>();
                foreach (SpawnFishData spawn in loc.Fish)
                {
                    bool familyQuestOnly = spawn.Condition?.Contains("PLAYER_SPECIAL_ORDER_RULE_ACTIVE Current LEGENDARY_FAMILY") == true && !spawn.Condition.Contains("!PLAYER_SPECIAL_ORDER_RULE_ACTIVE");

                    string place = locName;
                    if (spawn.FishAreaId is not null)
                    {
                        string? area = loc.FishAreas?.TryGetValue(spawn.FishAreaId, out var areaData) == true ? ParseName(areaData.DisplayName) : null;
                        place += $" ({area ?? SpaceOut(spawn.FishAreaId)})";
                    }
                    if (familyQuestOnly)
                        place += " " + i18n.Get("tracker.where.familyquest");

                    var ids = new List<string?> { spawn.ItemId };
                    if (spawn.RandomItemId is not null)
                        ids.AddRange(spawn.RandomItemId);
                    foreach (string? rawId in ids)
                    {
                        if (string.IsNullOrWhiteSpace(rawId))
                            continue;
                        Match borrow = Regex.Match(rawId, @"^LOCATION_FISH (\S+)");
                        if (borrow.Success)
                        {
                            borrowed.Add((locKey, place, borrow.Groups[1].Value, spawn.IgnoreFishDataRequirements));
                            continue;
                        }
                        if (rawId.Contains(' '))
                            continue; // other item queries, e.g. SECRET_NOTE_OR_ITEM
                        list.Add(new Spot(ItemRegistry.QualifyItemId(rawId) ?? rawId, place, SeasonsFor(spawn), spawn.IgnoreFishDataRequirements));
                    }
                }
            }

            // Pass 2: "LOCATION_FISH Forest …" means "this water has the Forest's fish" (farm types, night market, festival).
            foreach ((string locKey, string locName, string fromKey, bool ignoreRules) in borrowed)
            {
                if (!spots.TryGetValue(fromKey, out var from))
                    continue;
                string fromName = ParseName(locations.GetValueOrDefault(fromKey)?.DisplayName) ?? SpaceOut(fromKey);
                string place = i18n.Get("tracker.where.borrowed", new { place = locName, from = fromName });
                foreach (Spot spot in from.Where(p => !p.Borrowed))
                    spots[locKey].Add(new Spot(spot.Fish, place, spot.Seasons, ignoreRules || spot.IgnoreRules) { Borrowed = true });
            }

            // Lines per fish
            var where = new Dictionary<string, List<string>>();
            var island = new HashSet<string>();
            var anyWeatherToday = new HashSet<string>();
            foreach ((string locKey, List<Spot> list) in spots)
            {
                if (locKey.StartsWith("Farm_") && !locKey.Equals(currentFarmKey, StringComparison.OrdinalIgnoreCase))
                    continue; // only this save's farm type

                foreach (Spot spot in list)
                {
                    string line = spot.Place;
                    if (spot.Seasons.Count > 0)
                        line += " — " + string.Join(", ", spot.Seasons.Select(SeasonName));
                    if (spot.IgnoreRules)
                        line += " " + i18n.Get("tracker.where.anyweather");

                    if (!where.TryGetValue(spot.Fish, out var lines))
                        where[spot.Fish] = lines = new List<string>();
                    if (!lines.Contains(line))
                        lines.Add(line);
                    if (locKey.StartsWith("Island"))
                        island.Add(spot.Fish);
                    if (spot.IgnoreRules && (spot.Seasons.Count == 0 || spot.Seasons.Contains(season)))
                        anyWeatherToday.Add(spot.Fish);
                }
            }

            var result = new List<FishInfo>();
            foreach ((string id, ObjectData data) in objects)
            {
                // Collection fish, plus legendaries the collection excludes (Qi's Extended Family), shown but not counted.
                bool legendary = data.ContextTags?.Contains("fish_legendary") == true;
                bool counted = IsCollectionFish(data);
                if (!counted && !(legendary && data.Type == "Fish" && data.Category == StardewValley.Object.FishCategory))
                    continue;

                string qid = "(O)" + id;
                ParsedItemData item = ItemRegistry.GetDataOrErrorItem(qid);
                var fish = new FishInfo(qid, item)
                {
                    Legendary = legendary,
                    CountsForCollection = counted,
                    InTank = inTanks.Contains(qid),
                    OnIsland = island.Contains(qid)
                };

                if (Game1.player.fishCaught.TryGetValue(qid, out int[]? caught) && caught.Length > 0)
                {
                    fish.Caught = true;
                    fish.TimesCaught = caught[0];
                    fish.BiggestSize = caught.Length > 1 ? caught[1] : 0;
                }

                if (fishData.TryGetValue(id, out string? raw))
                    ReadFishData(fish, raw);

                if (where.TryGetValue(qid, out var places))
                    fish.Locations.AddRange(places);
                else if (fish.IsTrapFish)
                    fish.Locations.Add(i18n.Get(fish.TrapWater == "ocean" ? "tracker.crabpot.ocean" : "tracker.crabpot.freshwater"));
                else if (id == "158")
                    fish.Locations.Add(i18n.Get("tracker.where.stonefish"));
                else if (id == "161")
                    fish.Locations.Add(i18n.Get("tracker.where.icepip"));

                bool seasonOk = fish.IsTrapFish || fish.OnIsland || fish.Seasons.Count == 0 || fish.Seasons.Contains(season);
                bool weatherOk = fish.Weather is null or "both" || (fish.Weather == "rainy") == raining;
                fish.CatchableToday = fish.HasFishData && ((seasonOk && weatherOk) || anyWeatherToday.Contains(qid));
                if (!counted)
                    fish.CatchableToday &= familyQuestActive; // only catchable during Qi's Extended Family quest

                result.Add(fish);
            }

            // Vanilla (numeric IDs) in collection order, then modded fish by name.
            return result
                .OrderBy(f => int.TryParse(f.QualifiedId.Substring(3), out int n) ? n : int.MaxValue)
                .ThenBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        /// <summary>The fish counted by the Collections tab (and by the tracker and trophies): Type Fish, category -4, not excluded.</summary>
        public static bool IsCollectionFish(ObjectData data)
        {
            return data.Type == "Fish" && data.Category == StardewValley.Object.FishCategory && !data.ExcludeFromFishingCollection;
        }

        /// <summary>One way to catch a fish: which fish, where, any season limit, and whether Data/Fish weather/time/season rules are ignored there.</summary>
        private sealed record Spot(string Fish, string Place, List<string> Seasons, bool IgnoreRules)
        {
            public bool Borrowed { get; init; }
        }

        /// <summary>Data/Fish format: name/difficulty/behavior/minSize/maxSize/times/seasons/weather/unused/maxDepth/spawnMult/depthMult/minLevel/tutorial. Trap fish: name/trap/chance/unused/water/minSize/maxSize/…</summary>
        private static void ReadFishData(FishInfo fish, string raw)
        {
            string[] f = raw.Split('/');
            fish.HasFishData = true;
            if (f.Length > 1 && f[1] == "trap")
            {
                fish.IsTrapFish = true;
                fish.TrapWater = f.Length > 4 ? f[4] : null;
                return;
            }

            if (f.Length > 1 && int.TryParse(f[1], out int difficulty)) fish.Difficulty = difficulty;
            if (f.Length > 2) fish.Behavior = f[2];
            if (f.Length > 5)
            {
                string[] t = f[5].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i + 1 < t.Length; i += 2)
                    if (int.TryParse(t[i], out int a) && int.TryParse(t[i + 1], out int b))
                        fish.Times.Add((a, b));
            }
            if (f.Length > 6) fish.Seasons.AddRange(f[6].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToLowerInvariant()));
            if (f.Length > 7) fish.Weather = f[7];
            if (f.Length > 12 && int.TryParse(f[12], out int level)) fish.MinFishingLevel = level;
        }

        /// <summary>Season limits set on one location's spawn entry (Season field or LOCATION_SEASON condition).</summary>
        private static List<string> SeasonsFor(SpawnFishData spawn)
        {
            if (spawn.Season.HasValue)
                return new List<string> { spawn.Season.Value.ToString().ToLowerInvariant() };
            Match m = Regex.Match(spawn.Condition ?? "", @"(?<!!)LOCATION_SEASON Here ((?:spring|summer|fall|winter| )+)", RegexOptions.IgnoreCase);
            return m.Success
                ? m.Groups[1].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToLowerInvariant()).ToList()
                : new List<string>();
        }

        /// <summary>Qualified IDs of every fish currently in a fish tank anywhere in the world.</summary>
        private static HashSet<string> FindFishInTanks()
        {
            var found = new HashSet<string>();
            Utility.ForEachLocation(location =>
            {
                foreach (Furniture furniture in location.furniture)
                    if (furniture is FishTankFurniture tank)
                        foreach (Item item in tank.heldItems)
                            if (item is not null)
                                found.Add(item.QualifiedItemId);
                return true;
            });
            return found;
        }

        public static string SeasonName(string season)
        {
            return Utility.TryParseEnum(season, out Season parsed) ? Utility.getSeasonNameFromNumber((int)parsed) : season;
        }

        private static string? ParseName(string? tokenized)
        {
            if (string.IsNullOrWhiteSpace(tokenized))
                return null;
            string parsed = TokenParser.ParseText(tokenized);
            return string.IsNullOrWhiteSpace(parsed) ? null : parsed;
        }

        /// <summary>"BeachNightMarket" -> "Beach Night Market".</summary>
        private static string SpaceOut(string key)
        {
            return Regex.Replace(key, "(?<=[a-z])(?=[A-Z])", " ");
        }
    }
}
