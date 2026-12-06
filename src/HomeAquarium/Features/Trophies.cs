using System;
using System.Linq;
using HomeAquarium.Features.FishTracker;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Delegates;

namespace HomeAquarium.Features
{
    /// <summary>
    /// F07: the game state query that unlocks the catch trophies in the catalogue.
    ///   BigDumbYak.HomeAquarium_SPECIES_CAUGHT_PERCENT &lt;percent&gt;
    /// True when the current player has caught at least that percentage of the fish species in the
    /// Collections tab (rounded up). Modded fish count, so the thresholds scale with fish mods.
    /// Plaques use vanilla PLAYER_HAS_CAUGHT_FISH instead.
    /// </summary>
    internal static class Trophies
    {
        public static void Register(IMonitor monitor)
        {
            GameStateQuery.Register(Ids.SpeciesCaughtPercentQuery, (query, context) =>
            {
                if (!ArgUtility.TryGetInt(query, 1, out int percent, out string error))
                    return GameStateQuery.Helpers.ErrorResult(query, error);
                (int caught, int total) = Progress(context.Player ?? Game1.player);
                return caught >= Required(percent, total);
            });
        }

        /// <summary>Species caught and total species, for this player.</summary>
        public static (int Caught, int Total) Progress(Farmer player)
        {
            var ids = Game1.objectData.Where(p => FishDataBuilder.IsCollectionFish(p.Value)).Select(p => "(O)" + p.Key).ToList();
            return (ids.Count(id => player.fishCaught.ContainsKey(id)), ids.Count);
        }

        /// <summary>Species needed for a percentage, rounded up (25% of 66 = 17).</summary>
        public static int Required(int percent, int total)
        {
            return (int)Math.Ceiling(total * percent / 100.0);
        }
    }
}
