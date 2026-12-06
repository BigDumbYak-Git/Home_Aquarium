# F07: Trophy room

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M6 | Data (+ C# query) |

## Player story
When I catch a legendary fish, its plaque appears in the Aquarium Catalogue for free. As I fill my fish collection I unlock bronze, silver, gold and iridium angler trophies to show off in my trophy room.

## Scope
- **In v1 (decided 2026-12-06):** 10 legendary plaques (wall), unlocked by catching that fish (Q7). 4 trophies (floor), unlocked at **25 / 50 / 75 / 100 %** of the fish species in the Collections tab. Everything is free once unlocked.
- **Thresholds:** percentages, rounded up, so they grow with fish mods. Vanilla (66 species): **17 / 33 / 50 / 66**. You suggested 16 / 32 / 54 / 66, but those don't match the percentages, so we used the percentages; this can change. With the test fish pack (68 species) the thresholds are 17 / 34 / 51 / 68.
- **Not in v1:** the blank "taxidermy" plaque that shows any fish you've caught. It's deferred to go with wall tanks (S07), because both draw a fish on wall furniture.

## Assets
| Asset | Where | Status |
|---|---|---|
| Trophy sheet | ASSETS A5 `assets/furniture/trophies.png` (16×4 tiles) | ⬜ placeholder |

Layout (tiles): plaques are 2×1, with the five legendaries on row 0 at x = 0, 2, 4, 6, 8 (Crimsonfish, Angler, Legend, Glacierfish, Mutant Carp). Row 1 holds the family plaques in the same columns (Son of Crimsonfish, Ms. Angler, Legend II, Glacierfish Jr., Radioactive Carp). Trophies are 1×2 at row 2, x = 0–3 (bronze, silver, gold, iridium). The blank plaque at (4,2) is unused until S07.

## Data (Content Patcher)
- `Data/Furniture`: `BigDumbYak.HomeAquarium_Plaque<Fish>` (painting, 2×1, wall) and `…_Trophy<Tier>` (decor, 1×2 → 1×1), tagged `homeaquarium_trophy`. That tag isn't `homeaquarium_decor`, so they only appear through the conditional entries below.
- `Data/Shops` → the catalogue's `Items`: one entry per item, price 0.
  - Plaques: `PLAYER_HAS_CAUGHT_FISH Current (O)<id>` (159, 160, 163, 775, 682, 898, 899, 900, 902, 901).
  - Trophies: `BigDumbYak.HomeAquarium_SPECIES_CAUGHT_PERCENT 25|50|75|100`.

## Code (C#)
[Features/Trophies.cs](../../src/HomeAquarium/Features/Trophies.cs) registers the `…_SPECIES_CAUGHT_PERCENT <percent>` game state query. It counts the same fish list as the tracker and the Collections tab. Dev commands:
- `ha_trophies` shows progress and thresholds.
- `ha_caught add|remove <fishId>` and `ha_caught fill <species>` fake catches. **Use these on test saves only.**

## Test script
Preconditions: `dotnet build`, then **restart** the game. Use a **test save**, because `ha_caught` changes your collection.

| # | Do | Expect |
|---|---|---|
| 1 | Load and check the console | No red or yellow lines from Home Aquarium |
| 2 | `ha_trophies` | Shows "Species caught: X of 66 (68 with the test pack)" and the 4 thresholds |
| 3 | Open the catalogue with no legendaries caught and under 25 % | No plaques, no trophies |
| 4 | `ha_caught add (O)159`, reopen the catalogue | Crimsonfish Plaque listed, free |
| 5 | Place it | Wall only, 2×1 |
| 6 | `ha_caught add (O)898`, reopen | Son of Crimsonfish Plaque listed too |
| 7 | `ha_caught fill 17` (vanilla) or the 25 % number from step 2, reopen | Bronze trophy listed, silver isn't |
| 8 | Fill to the 50 / 75 / 100 % numbers, reopen each time | Silver, gold and iridium appear in turn |
| 9 | Place all 4 trophies | Floor items, 1×1 footprint |
| 10 | `ha_caught remove (O)159`, reopen | Crimsonfish Plaque no longer listed (owned ones stay) |
| 11 | Open the fish tracker | "Caught X of Y" matches `ha_trophies` |
| 12 | Save, reload | Placed plaques and trophies are still there |

## Stage log
- [x] 1 Spec'd — 2026-12-06 (unlock after catching, 25/50/75/100 %, free; taxidermy plaque → with S07)
- [x] 2 Testable — 2026-12-06: all 12 steps pass (with the test pack: 68 species, thresholds 17/34/51/68). Found: the family legendaries weren't in the tracker; see F06.
- [ ] 3 Art-final —
- [ ] 4 Done —
