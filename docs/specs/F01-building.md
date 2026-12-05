# F01 — Building

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M1 | Data (+ C# dev commands) |

## Player story
After unlocking it (F09), I can order a Home Aquarium from Robin, place it on my farm like a Shed, and walk inside.

## Scope
- **In v1:** a Robin's-menu entry, a 7×3 footprint, a door, can be moved and demolished like vanilla buildings, an interior map (F02).
- **Not in v1:** upgrades (e.g. "Big Aquarium"), paint mask / recolouring, seasonal skins (M8 optional).

## Assets
| Asset | Where | Size | Status |
|---|---|---|---|
| Exterior | ASSETS A1 `assets/buildings/exterior.png` | 112×128 | ⬜ placeholder |

## Data (Content Patcher)
- `Load` `Buildings/BigDumbYak.HomeAquarium` ← exterior.png
- `EditData` `Data/Buildings` → entry `BigDumbYak.HomeAquarium`: Size 7×3, HumanDoor (3,2), Builder Robin, BuildCost/BuildMaterials (Q4), `BuildCondition: PLAYER_HAS_MAIL Current BigDumbYak.HomeAquarium_Unlocked Any`, `IndoorMap: BigDumbYak.HomeAquarium_Interior`, `IndoorMapType: StardewValley.Shed`.
- Dev overrides: `UnlockMode=Always` removes BuildCondition; `InstantBuild=true` sets BuildDays 0.

## Code (C#)
Dev commands only (`ha_build`, `ha_unlock`, `ha_status`). Already written.

## Open questions
- [ ] Q3: more than one aquarium per farm? → *default yes*
- [ ] Q4: price and materials → *default 20,000g, 200 wood, 100 stone, 20 refined quartz*

## Test script
Preconditions: `AquaTest`, dev config defaults (`UnlockMode=Always`, `InstantBuild=true`), plenty of money and materials.

| # | Do | Expect |
|---|---|---|
| 1 | Launch the game and check the SMAPI console | Both `Home Aquarium` and `[CP] Home Aquarium` are listed. No red text from them. |
| 2 | Load AquaTest, type `ha_status` | Prints the unlock flag, building count 0, etc. |
| 3 | Visit Robin and open the construction menu | "Home Aquarium" is listed with the placeholder sprite, its cost and materials |
| 4 | Build it on the farm and sleep one night | Building stands on the farm (blue placeholder) |
| 5 | Walk into the door | You enter the interior (your prototype map) |
| 6 | Walk out the exit warp | You arrive in front of the building's door, not some random farm tile |
| 7 | Place a piece of furniture inside, apply wallpaper and flooring | All three work |
| 8 | Save, quit to title, reload | Building, furniture and wallpaper are all still there |
| 9 | Move the building with Robin, re-enter, exit | Exit warp follows the new door position |
| 10 | Alternative to steps 3–4: `ha_build 60 15` (any clear spot) | Instantly built, enterable |
| 11 | Set `UnlockMode` to `Quest`, `patch reload BigDumbYak.HomeAquarium.CP`, check Robin | Not listed. After `ha_unlock`: listed. |

**Edge cases (Stage 4):** demolish with furniture inside (vanilla should block or return items), farmhand enters, two aquariums each keep separate interiors.

## Stage log
- [x] 1 Spec'd — 2026-12-03
- [x] 2 Testable — 2026-12-05: all 11 steps pass, no console errors. Steps 1–8 passed 2026-12-04 (two fixes on the way: the `walls_and_floors` tilesheet was added, and the wall/floor tags were realigned). Step 10 (`ha_build`) passes, and two aquariums keep separate interiors. Step 9: moving with Robin keeps all contents and the exit follows the new door. Step 11: `UnlockMode=Quest` hides it, and `ha_unlock`/`ha_relock` toggle it.
- [ ] 3 Art-final —
- [ ] 4 Done —
