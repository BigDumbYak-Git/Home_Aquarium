# F06: Fish-tracking computer

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M5 | C# (+ furniture data) |

## Player story
I right-click the computer in my aquarium office and see every fish in the game, including modded ones: which I've caught, which are in my tanks, and where and when to find the rest.

## Scope
- **In v1:** a grid of every fish, with a details panel for the selected fish. Filters: All, Missing, Catchable today and Legendary. Caught fish show in colour; uncaught fish show as a silhouette. Legendary fish have a gold cell, and fish that are in one of your tanks have a blue dot.
- **Details panel:** name and sprite, times caught and biggest size, legendary / in-tank badges, seasons, weather, time of day, difficulty and behaviour, minimum fishing level, and every location.
- **Modded fish (decided 2026-12-06):** supported as far as their mod provides the data. The fish list comes from `Data/Objects` (`Type: Fish`, category −4, not `ExcludeFromFishingCollection`). The when-and-how comes from `Data/Fish`, and the where comes from `Data/Locations`. A fish without `Data/Fish` shows "Its mod doesn't include fishing data"; one without locations shows "Unknown".
- **Not in v1:** full controller navigation of the grid (the shoulder buttons change page, and the mouse does the rest), and sorting options.

## Where the data comes from
| Shown | Source | Limits |
|---|---|---|
| Caught, count, biggest | `Game1.player.fishCaught` | Current player only |
| In a tank | Every `FishTankFurniture` in every loaded location | On a farmhand, only locations loaded for them |
| Legendary | Context tag `fish_legendary` | Modded legendaries need that tag. Qi's Extended Family fish (excluded from the collection) are **shown but not counted**: they have a note, "(during Qi's quest)" locations, and are catchable today only while that quest is active. |
| Seasons / weather / time / difficulty / level | `Data/Fish` | |
| Where | `Data/Locations` → `Fish`, with fish area and per-location season limits. `LOCATION_FISH X` entries (farm types, Night Market, Desert Festival) list X's fish as "same fish as X". Spots with `IgnoreFishDataRequirements` are marked "(any weather/time)". | Only this save's farm type. Qi's Extended Family entries are skipped. Stonefish and Ice Pip (Mines) use fixed text. Crab-pot fish show ocean or fresh water. **Game-coded spots aren't in the data**, e.g. the Beach Farm's freshwater ponds. |
| Catchable today | Season (Ginger Island counts as any season) and weather, or any "(any weather/time)" spot in season | **Approximate:** ignores time of day, location and special conditions |

## Assets
| Asset | Where | Status |
|---|---|---|
| Computer sprite | ASSETS A4 `office.png` (1,0), 2×2 → 2×1 | ⬜ placeholder |
| Menu UI | ASSETS A6 | uses vanilla menu textures for now; custom art is optional |

## Data / code
- `Data/Furniture` → `BigDumbYak.HomeAquarium_FishComputer`, tagged `homeaquarium_decor`, so it's **free in the catalogue** (the catalogue now lists 22 decor items).
- [Features/FishTracker/](../../src/HomeAquarium/Features/FishTracker/): `FishDataBuilder.cs` (reads the data), `FishTrackerMenu.cs` (the UI) and `FishInfo.cs`. Text is in `src/HomeAquarium/i18n/default.json`.
- [Features/FurnitureClicks.cs](../../src/HomeAquarium/Features/FurnitureClicks.cs): a shared right-click handler for the catalogue and the computer.
- Dev command `ha_tracker` opens the menu without the computer.

## Test script
Preconditions: `dotnet build`, then **restart** the game. Use a save with a few fish caught and at least one fish in a tank.

| # | Do | Expect |
|---|---|---|
| 1 | Load the save and check the console | No red or yellow lines from Home Aquarium |
| 2 | Take the Fish Tracker Computer from the catalogue (free), place it and right-click it | The menu opens. The catalogue itself still opens its shop. |
| 3 | Look at the grid | Caught fish in colour, others as dark silhouettes. Legendary fish have gold cells. Your tank fish have a blue dot. "Caught X of Y" matches your Collections tab (vanilla: 66 fish incl. crab pot). |
| 4 | Hover a cell, then click it | Hover shows the name; the click shows details on the right |
| 5 | Check a few known fish: Catfish, Sturgeon, Lobster, Stonefish, Crimsonfish | Seasons, weather, times and locations look right. Lobster: "Crab pot in ocean water". Stonefish: "The Mines (floor 20)". |
| 6 | Click each filter | Missing = uncaught only. Catchable today = fits today's season and weather. Legendary = 10 (5 legendaries and 5 from Qi's Extended Family). |
| 7 | Page with the arrows, the mouse wheel, or LB/RB | Pages change; arrows hide at the ends |
| 8 | Put a new fish in a tank, reopen | The blue dot appears on it |
| 9 | Catch a new fish, reopen | Shown in colour, with count and size |
| 10 | Close with Esc or the X | Menu closes, game continues |
| 11 | *(Test fish pack installed)* look at the last page | Test Guppy: details, Where = Pelican Town. Test Mystery Fish: "Its mod doesn't include fishing data", Where = Unknown. "Caught X of Y" is now out of 68. |
| 12 | Catch a Test Guppy in the Pelican Town river, reopen | Shown in colour, with count and size |

## Stage log
- [x] 1 Spec'd — 2026-12-06 (fish entries, legendary + in-tank, modded support decided)
- [x] 2 Testable — 2026-12-06 run 3: all steps pass. The whole details panel scrolls; the menu fits a ~1180×740 window; it re-fits when the window is resized. Run 1: steps 1–10 pass (controller not tested; step 11 needs a fish mod). Fixes for run 2: the Where list scrolls with the mouse wheel over the panel (it was cut off as "...and N more"); time ranges used an en dash the font lacks; the legend text overlapped; farms and others that borrow another location's fish (`LOCATION_FISH`) are now listed. A Sunfish caught in the rain on the Beach Farm turned out to be the save's **first-ever catch**. The game's tutorial-catch fallback (`GameLocation.GetFishFromLocationData`, checked with Mono.Cecil) gives a Sunfish when no tutorial fish fits the spot, ignoring weather and location. That isn't a tracker bug. Step 11 waits for a fish mod. Run 2: steps 1–4 and 6–12 pass (68 fish with the test pack; the Test Guppy, once caught, shows in colour). Step 5 fails: the details panel is still too short on a ~1180×740 window, so the Where list had no room, and the legend was cut off at the bottom. Fixes for run 3: the whole details panel below the name scrolls, and the grid shows fewer rows (and more pages) when the window is short, so the menu always fits.
- 2026-12-06 follow-up (from F07 testing): the Qi family legendaries are now listed in All and Legendary, not counted in "Caught X of Y" or Missing. Re-check: the Legendary filter shows 10, and the count is unchanged.
- [ ] 3 Art-final —
- [ ] 4 Done —
