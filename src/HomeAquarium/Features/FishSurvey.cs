using System.Collections.Generic;
using System.Linq;
using HomeAquarium.Features.FishTracker;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Objects;
using StardewValley.SpecialOrders;

namespace HomeAquarium.Features
{
    /// <summary>
    /// F09: "Willy's Fish Survey" counts DIFFERENT species. Vanilla special-order objectives only count
    /// total catches and can't be extended (types are looked up inside the game's own assembly), so the
    /// order uses a Fish objective that never matches, and this class adds 1 each time the player catches a
    /// species they haven't caught yet during this order. Previously-caught species count too.
    /// </summary>
    internal sealed class FishSurvey
    {
        /// <summary>Player modData: "<due date>|<qualified id>,<qualified id>,…" for the running order.</summary>
        public const string SpeciesKey = Ids.Prefix + "_SurveySpecies";

        /// <summary>Player modData: the due date we already extended to 14 days, so it's done once per order.</summary>
        public const string ExtendedKey = Ids.Prefix + "_SurveyExtended";

        /// <summary>Player modData: the day (total days) the survey was found expired, so Willy re-offers it a week later.</summary>
        public const string FailedKey = Ids.Prefix + "_SurveyFailedDay";

        /// <summary>Days between the survey expiring and Willy's "try again" letter.</summary>
        public const int RetryDelayDays = 7;

        private readonly IMonitor monitor;
        /// <summary>Last seen catch count per fish, to notice new catches.</summary>
        private readonly Dictionary<string, int> lastCounts = new();

        public FishSurvey(IModHelper helper, IMonitor monitor)
        {
            this.monitor = monitor;
            helper.Events.GameLoop.SaveLoaded += (_, _) => this.Snapshot();
            helper.Events.GameLoop.DayStarted += (_, _) =>
            {
                this.Snapshot();
                this.CheckForRetry();
            };
            helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        }

        /// <summary>
        /// If the survey expired (a survey ran before, no running order, never completed, not unlocked), send Willy's
        /// "try again" letter a week later. Reading it runs "%action AddSpecialOrder", which starts a fresh order.
        /// Repeats as often as the player lets it expire.
        /// </summary>
        private void CheckForRetry()
        {
            Farmer player = Game1.player;
            // "A survey has run before": the cutscene was seen, or we extended an order (also true after 'ha_quest order').
            bool surveyStarted = player.eventsSeen.Contains(Ids.WillyEvent) || player.modData.ContainsKey(ExtendedKey);
            bool waiting = surveyStarted
                && !player.mailReceived.Contains(Ids.UnlockedFlag)
                && !player.team.completedSpecialOrders.Contains(Ids.FishSurveyOrder)
                && ActiveOrder() is null
                && !player.mailbox.Contains(Ids.WillyRetryLetter);
            if (!waiting)
            {
                player.modData.Remove(FailedKey);
                return;
            }

            int today = WorldDate.Now().TotalDays;
            if (!player.modData.TryGetValue(FailedKey, out string? raw) || !int.TryParse(raw, out int failedDay))
            {
                player.modData[FailedKey] = today.ToString();
                this.monitor.Log($"Fish survey expired; Willy will offer it again in {RetryDelayDays} days.", LogLevel.Trace);
                return;
            }
            if (today - failedDay >= RetryDelayDays)
                SendRetryLetter();
        }

        /// <summary>Put Willy's "try again" letter in the mailbox now (it can be read again each time).</summary>
        public static void SendRetryLetter()
        {
            Farmer player = Game1.player;
            player.mailReceived.Remove(Ids.WillyRetryLetter);
            if (!player.mailbox.Contains(Ids.WillyRetryLetter))
                player.mailbox.Add(Ids.WillyRetryLetter);
            player.modData.Remove(FailedKey);
        }

        public static SpecialOrder? ActiveOrder()
        {
            return Game1.player.team.specialOrders.FirstOrDefault(o => o.questKey.Value == Ids.FishSurveyOrder && o.questState.Value == SpecialOrderStatus.InProgress);
        }

        /// <summary>Species already counted for the running order.</summary>
        public static HashSet<string> CountedSpecies(SpecialOrder order)
        {
            if (Game1.player.modData.TryGetValue(SpeciesKey, out string? raw))
            {
                string[] parts = raw.Split('|', 2);
                if (parts.Length == 2 && parts[0] == order.dueDate.Value.ToString())
                    return parts[1].Split(',', System.StringSplitOptions.RemoveEmptyEntries).ToHashSet();
            }
            return new HashSet<string>(); // new order (different due date): start fresh
        }

        private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady || !e.IsMultipleOf(15))
                return;

            this.ExtendToFullTwoWeeks();

            // Find fish whose catch count went up since last check.
            var newlyCaught = new List<string>();
            foreach ((string id, int[] value) in Game1.player.fishCaught.Pairs)
            {
                int count = value.Length > 0 ? value[0] : 0;
                if (!this.lastCounts.TryGetValue(id, out int before) || count > before)
                    newlyCaught.Add(id);
                this.lastCounts[id] = count;
            }
            if (newlyCaught.Count == 0)
                return;

            SpecialOrder? order = ActiveOrder();
            if (order is null || order.objectives.Count == 0)
                return;

            HashSet<string> counted = CountedSpecies(order);
            foreach (string id in newlyCaught)
            {
                string localId = id.StartsWith("(O)") ? id.Substring(3) : id;
                if (!Game1.objectData.TryGetValue(localId, out ObjectData? data) || !FishDataBuilder.IsCollectionFish(data) || !counted.Add(id))
                    continue;

                order.objectives[0].IncrementCount(1);
                this.monitor.Log($"Fish survey: new species {id} ({counted.Count} so far).", LogLevel.Trace);
            }
            Game1.player.modData[SpeciesKey] = $"{order.dueDate.Value}|{string.Join(",", counted)}";
        }

        /// <summary>
        /// Vanilla "TwoWeeks" ends on the Sunday of next week (it's meant for board orders posted on Mondays), so
        /// an order from a cutscene on a Thursday only gets 11 days. The first time we see a new survey order, we
        /// move its due date to a full 14 days from today. Before any fish are counted, so the species list (keyed
        /// by due date) starts clean.
        /// </summary>
        private void ExtendToFullTwoWeeks()
        {
            if (!Context.IsMainPlayer)
                return;
            SpecialOrder? order = ActiveOrder();
            if (order is null)
                return;
            if (Game1.player.modData.TryGetValue(ExtendedKey, out string? done) && done == order.dueDate.Value.ToString())
                return;

            int due = WorldDate.Now().TotalDays + 14;
            if (order.dueDate.Value < due)
                order.dueDate.Value = due;
            Game1.player.modData[ExtendedKey] = order.dueDate.Value.ToString();
            this.monitor.Log($"Fish survey: due date set to 14 days from today (day {order.dueDate.Value}).", LogLevel.Trace);
        }

        private void Snapshot()
        {
            this.lastCounts.Clear();
            foreach ((string id, int[] value) in Game1.player.fishCaught.Pairs)
                this.lastCounts[id] = value.Length > 0 ? value[0] : 0;
        }
    }
}
