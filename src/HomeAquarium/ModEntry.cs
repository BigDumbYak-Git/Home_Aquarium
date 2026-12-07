using System;
using System.Linq;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Buildings;

namespace HomeAquarium
{
    /// <summary>
    /// SMAPI entry point. Keep this file thin: each feature gets its own class
    /// (e.g. Features/Stairs.cs, Features/FishComputer.cs) once it grows past a few lines.
    /// </summary>
    internal sealed class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            // Feature: two floors in one map (see docs/specs/F02-interior.md).
            GameLocation.RegisterTouchAction(Ids.StairsTouchAction, this.OnStairsTouched);

            // F03: modded fish without tank data can still go in tanks.
            _ = new Features.AquariumFallback(helper, this.Monitor);

            // F07: game state query for the catch-trophy unlocks.
            Features.Trophies.Register(this.Monitor);

            // F09: Willy's special order counts different species.
            _ = new Features.FishSurvey(helper, this.Monitor);

            // Right-click handlers for our furniture.
            var clicks = new Features.FurnitureClicks(helper);
            Features.Catalogue.Register(clicks, this.Monitor);   // F05, docs/specs/F05-catalogue.md
            clicks.Register(Ids.FishComputerQualified, _ => this.OpenFishTracker()); // F06, docs/specs/F06-computer.md

            this.RegisterDevCommands(helper);
        }

        /*********
        ** Stairs
        *********/
        /// <summary>
        /// Map tile property on the Back layer: TouchAction BigDumbYak.HomeAquarium_Stairs X Y
        /// Warps the player to tile (X, Y) inside the SAME building interior, so each
        /// aquarium on the farm keeps its own upstairs. Land the player on a tile that
        /// does not itself have a stairs TouchAction, or they will bounce back.
        /// </summary>
        private void OnStairsTouched(GameLocation location, string[] args, Farmer who, Vector2 tile)
        {
            // args[0] is the action name itself.
            if (args.Length < 3 || !int.TryParse(args[1], out int x) || !int.TryParse(args[2], out int y))
            {
                this.Monitor.Log($"Bad stairs TouchAction at {tile} in {location.NameOrUniqueName}: '{string.Join(" ", args)}'. Expected: {Ids.StairsTouchAction} X Y", LogLevel.Warn);
                return;
            }

            if (!who.IsLocalPlayer)
                return;

            var request = new LocationRequest(location.NameOrUniqueName, location.isStructure.Value, location);
            Game1.warpFarmer(request, x, y, who.FacingDirection);
        }

        /*********
        ** Dev / test commands (type these in the SMAPI console window)
        *********/
        private void RegisterDevCommands(IModHelper helper)
        {
            helper.ConsoleCommands.Add("ha_status", "Show Home Aquarium debug status.", (_, _) =>
            {
                if (!this.RequireSave()) return;
                int count = Game1.getFarm().buildings.Count(b => b.buildingType.Value == Ids.Building);
                this.Monitor.Log($"Unlocked flag: {Game1.player.mailReceived.Contains(Ids.UnlockedFlag)}", LogLevel.Info);
                this.Monitor.Log($"Aquarium buildings on farm: {count}", LogLevel.Info);
                this.Monitor.Log($"Fish species caught: {Game1.player.fishCaught.Count()}", LogLevel.Info);
                this.Monitor.Log($"Fishing level: {Game1.player.FishingLevel}", LogLevel.Info);
            });

            helper.ConsoleCommands.Add("ha_unlock", "Give yourself the unlock flag (building appears at Robin's).", (_, _) =>
            {
                if (!this.RequireSave()) return;
                Game1.player.mailReceived.Add(Ids.UnlockedFlag);
                this.Monitor.Log($"Added mail flag {Ids.UnlockedFlag}.", LogLevel.Info);
            });

            helper.ConsoleCommands.Add("ha_relock", "Remove the unlock flag (to re-test the questline).", (_, _) =>
            {
                if (!this.RequireSave()) return;
                Game1.player.mailReceived.Remove(Ids.UnlockedFlag);
                this.Monitor.Log($"Removed mail flag {Ids.UnlockedFlag}.", LogLevel.Info);
            });

            helper.ConsoleCommands.Add("ha_mail", "Check or remove a letter/mail flag for the current player. Usage: ha_mail <check|remove> <mailId>", (_, args) =>
            {
                if (!this.RequireSave()) return;
                if (args.Length < 2 || (args[0] != "check" && args[0] != "remove"))
                {
                    this.Monitor.Log("Usage: ha_mail <check|remove> <mailId>   e.g. ha_mail remove BigDumbYak.HomeAquarium_Catalogue", LogLevel.Info);
                    return;
                }
                string id = args[1];
                Farmer player = Game1.player;
                string state = $"received={player.mailReceived.Contains(id)}, in mailbox={player.mailbox.Contains(id)}, tomorrow={player.mailForTomorrow.Contains(id)}";
                if (args[0] == "remove")
                {
                    player.mailReceived.Remove(id);
                    while (player.mailbox.Remove(id)) { }
                    player.mailForTomorrow.Remove(id);
                    this.Monitor.Log($"Removed '{id}' (was: {state}). Re-open shops to see the change.", LogLevel.Info);
                }
                else
                    this.Monitor.Log($"'{id}': {state}", LogLevel.Info);
            });

            helper.ConsoleCommands.Add("ha_build", "Instantly build an aquarium on the farm. Usage: ha_build <tileX> <tileY>", (_, args) =>
            {
                if (!this.RequireSave()) return;
                if (args.Length < 2 || !int.TryParse(args[0], out int x) || !int.TryParse(args[1], out int y))
                {
                    this.Monitor.Log("Usage: ha_build <tileX> <tileY>  (top-left tile of the 7x3 footprint, on the Farm)", LogLevel.Info);
                    return;
                }

                Farm farm = Game1.getFarm();
                bool ok = farm.buildStructure(Ids.Building, new Vector2(x, y), Game1.player, out Building? building, magicalConstruction: true, skipSafetyChecks: true);
                if (ok && building != null)
                {
                    building.daysOfConstructionLeft.Value = 0;
                    this.Monitor.Log($"Built {Ids.Building} at ({x}, {y}). Walk to its door to enter.", LogLevel.Info);
                }
                else
                    this.Monitor.Log($"Couldn't build at ({x}, {y}). Is the area clear, and does Data/Buildings contain '{Ids.Building}'? Try: patch export Data/Buildings", LogLevel.Warn);
            });

            helper.ConsoleCommands.Add("ha_gsq", "Check a game state query against the current save. Usage: ha_gsq <query...>", (_, args) =>
            {
                if (!this.RequireSave()) return;
                string query = string.Join(" ", args);
                bool result = GameStateQuery.CheckConditions(query);
                this.Monitor.Log($"{query}  =>  {result}", LogLevel.Info);
            });

            helper.ConsoleCommands.Add("ha_tanks", "Give yourself one of each Home Aquarium tank.", (_, _) =>
            {
                if (this.RequireSave())
                    this.GiveFurniture(Ids.Tanks);
            });

            helper.ConsoleCommands.Add("ha_tracker", "Open the fish-tracking computer menu without the furniture.", (_, _) =>
            {
                if (this.RequireSave())
                    this.OpenFishTracker();
            });

            helper.ConsoleCommands.Add("ha_give", "Give yourself any item by ID. Usage: ha_give <itemId> [count]   e.g. ha_give (O)BigDumbYak.HATest_Guppy 3", (_, args) =>
            {
                if (!this.RequireSave()) return;
                if (args.Length < 1)
                {
                    this.Monitor.Log("Usage: ha_give <itemId> [count]", LogLevel.Info);
                    return;
                }
                int count = args.Length > 1 && int.TryParse(args[1], out int n) ? n : 1;
                Item? item = ItemRegistry.Create(args[0], count, allowNull: true);
                if (item is null)
                {
                    this.Monitor.Log($"No item with ID '{args[0]}'.", LogLevel.Warn);
                    return;
                }
                Game1.player.addItemByMenuIfNecessary(item);
                this.Monitor.Log($"Gave {count}x {item.DisplayName}.", LogLevel.Info);
            });

            helper.ConsoleCommands.Add("ha_trophies", "Show fish-species progress towards each catch trophy.", (_, _) =>
            {
                if (!this.RequireSave()) return;
                (int caught, int total) = Features.Trophies.Progress(Game1.player);
                string tiers = string.Join(", ", Ids.TrophyPercents.Select(p =>
                {
                    int need = Features.Trophies.Required(p, total);
                    return $"{p}% = {need} {(caught >= need ? "✔" : "")}";
                }));
                this.Monitor.Log($"Species caught: {caught} of {total}. Trophies: {tiers}", LogLevel.Info);
            });

            helper.ConsoleCommands.Add("ha_caught", "TEST SAVES ONLY: edit which fish you've caught. Usage: ha_caught add <fishId> | remove <fishId> | fill <speciesCount>", (_, args) =>
            {
                if (!this.RequireSave()) return;
                Farmer player = Game1.player;
                string usage = "Usage: ha_caught add (O)159 | ha_caught remove (O)159 | ha_caught fill 33  (fill marks uncaught collection fish as caught until you have that many species)";
                if (args.Length < 2)
                {
                    this.Monitor.Log(usage, LogLevel.Info);
                    return;
                }
                switch (args[0])
                {
                    case "add":
                    case "remove":
                        string qid = ItemRegistry.QualifyItemId(args[1]) ?? args[1];
                        if (args[0] == "add")
                            player.fishCaught[qid] = new[] { 1, 1 };
                        else
                            player.fishCaught.Remove(qid);
                        this.Monitor.Log($"{(args[0] == "add" ? "Marked" : "Unmarked")} {qid} as caught. Re-open the catalogue to see changes.", LogLevel.Info);
                        break;

                    case "fill" when int.TryParse(args[1], out int target):
                        int added = 0;
                        foreach (string id in Game1.objectData.Where(p => Features.FishTracker.FishDataBuilder.IsCollectionFish(p.Value)).Select(p => "(O)" + p.Key))
                        {
                            if (Features.Trophies.Progress(player).Caught >= target)
                                break;
                            if (!player.fishCaught.ContainsKey(id))
                            {
                                player.fishCaught[id] = new[] { 1, 1 };
                                added++;
                            }
                        }
                        this.Monitor.Log($"Marked {added} more species as caught. Now {Features.Trophies.Progress(player).Caught} of {Features.Trophies.Progress(player).Total}.", LogLevel.Info);
                        break;

                    default:
                        this.Monitor.Log(usage, LogLevel.Info);
                        break;
                }
            });

            helper.ConsoleCommands.Add("ha_quest", "Test Willy's questline. Usage: ha_quest status | letter | order | fail | retry | reset", (_, args) =>
            {
                if (!this.RequireSave()) return;
                Farmer player = Game1.player;
                switch (args.FirstOrDefault())
                {
                    case "status":
                    {
                        var order = Features.FishSurvey.ActiveOrder();
                        string orderText = order is null
                            ? (player.team.completedSpecialOrders.Contains(Ids.FishSurveyOrder) ? "completed" : "not active")
                            : $"active, {order.objectives[0].GetCount()}/{order.objectives[0].GetMaxCount()} species ({string.Join(", ", Features.FishSurvey.CountedSpecies(order))})";
                        this.Monitor.Log(
                            $"Fishing level {player.FishingLevel}, Willy hearts {player.getFriendshipHeartLevelForNPC("Willy")}\n" +
                            $"Willy letter: received={player.mailReceived.Contains(Ids.WillyLetter)}, in mailbox={player.mailbox.Contains(Ids.WillyLetter)}\n" +
                            $"Cutscene seen: {player.eventsSeen.Contains(Ids.WillyEvent)}\n" +
                            $"Special order: {orderText}\n" +
                            $"Retry letter: in mailbox={player.mailbox.Contains(Ids.WillyRetryLetter)}, expired on day={(player.modData.TryGetValue(Features.FishSurvey.FailedKey, out string? failed) ? failed : "-")} (today {WorldDate.Now().TotalDays}, letter after {Features.FishSurvey.RetryDelayDays} days)\n" +
                            $"Unlocked: {player.mailReceived.Contains(Ids.UnlockedFlag)}, Robin letter: received={player.mailReceived.Contains(Ids.RobinLetter)}, tomorrow={player.mailForTomorrow.Contains(Ids.RobinLetter)}",
                            LogLevel.Info);
                        break;
                    }

                    case "letter":
                        player.mailbox.Add(Ids.WillyLetter);
                        this.Monitor.Log("Willy's letter is in your mailbox. Read it, then enter the Fish Shop between 9am and 5pm.", LogLevel.Info);
                        break;

                    case "order":
                        player.team.AddSpecialOrder(Ids.FishSurveyOrder);
                        this.Monitor.Log("Added Willy's Fish Survey (skipping the letter and cutscene).", LogLevel.Info);
                        break;

                    case "reset":
                        foreach (string mail in new[] { Ids.WillyLetter, Ids.RobinLetter, Ids.UnlockedFlag, Ids.WillyRetryLetter })
                        {
                            player.mailReceived.Remove(mail);
                            while (player.mailbox.Remove(mail)) { }
                            player.mailForTomorrow.Remove(mail);
                        }
                        player.eventsSeen.Remove(Ids.WillyEvent);
                        player.triggerActionsRun.Remove(Ids.WillyLetter);
                        player.team.specialOrders.RemoveWhere(o => o.questKey.Value == Ids.FishSurveyOrder);
                        player.team.completedSpecialOrders.Remove(Ids.FishSurveyOrder);
                        player.modData.Remove(Features.FishSurvey.SpeciesKey);
                        player.modData.Remove(Features.FishSurvey.ExtendedKey);
                        player.modData.Remove(Features.FishSurvey.FailedKey);
                        this.Monitor.Log("Questline reset: letters, cutscene, special order and unlock flag removed. The letter trigger re-checks tomorrow morning. SLEEP to save this: quitting without saving undoes the reset.", LogLevel.Info);
                        break;

                    case "fail":
                    {
                        var order = Features.FishSurvey.ActiveOrder();
                        if (order is null)
                        {
                            this.Monitor.Log("The survey isn't running.", LogLevel.Info);
                            break;
                        }
                        order.dueDate.Value = WorldDate.Now().TotalDays;
                        player.modData[Features.FishSurvey.ExtendedKey] = order.dueDate.Value.ToString(); // don't re-extend it
                        this.Monitor.Log($"The survey now expires tonight. Willy's retry letter comes {Features.FishSurvey.RetryDelayDays} days after that (or use 'ha_quest retry').", LogLevel.Info);
                        break;
                    }

                    case "retry":
                        Features.FishSurvey.SendRetryLetter();
                        this.Monitor.Log("Willy's retry letter is in your mailbox. Reading it restarts the survey.", LogLevel.Info);
                        break;

                    default:
                        this.Monitor.Log("Usage: ha_quest status | letter | order | fail | retry | reset", LogLevel.Info);
                        break;
                }
            });

            helper.ConsoleCommands.Add("ha_catalogue", "Give yourself an Aquarium Catalogue (normally mailed when an aquarium is built).", (_, _) =>
            {
                if (this.RequireSave())
                    this.GiveFurniture(Ids.Catalogue);
            });
        }

        private void OpenFishTracker()
        {
            try
            {
                Game1.activeClickableMenu = new Features.FishTracker.FishTrackerMenu(this.Helper.Translation);
            }
            catch (Exception ex)
            {
                this.Monitor.Log($"Couldn't open the fish tracker:\n{ex}", LogLevel.Error);
            }
        }

        private void GiveFurniture(params string[] ids)
        {
            foreach (string id in ids)
            {
                Item? item = ItemRegistry.Create("(F)" + id, allowNull: true);
                if (item is null)
                {
                    this.Monitor.Log($"'{id}' isn't in Data/Furniture. Is the [CP] pack loaded? Try: patch export Data/Furniture", LogLevel.Warn);
                    continue;
                }
                Game1.player.addItemByMenuIfNecessary(item);
                this.Monitor.Log($"Gave {item.DisplayName}.", LogLevel.Info);
            }
        }

        private bool RequireSave()
        {
            if (Context.IsWorldReady)
                return true;
            this.Monitor.Log("Load a save first.", LogLevel.Info);
            return false;
        }
    }
}
