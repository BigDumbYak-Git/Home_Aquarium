# F03: Fish tanks

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M3 | Data (+ C# dev command; modded-fish fallback later) |

## Player story
My aquarium comes with a small and a large tank already set up. I can buy more tanks in five sizes, stock them with any fish I've caught, and move them around like any other furniture.

## Scope
- **In v1:** five floor tanks (Small, Medium, Large, Wide, Grand). Two are pre-placed in every new aquarium. Fish display, feeding, hats and pickup all come from vanilla.
- **Not in v1:** tabletop and wall-mounted tanks (Q1, stretch goal S07), and selling the tanks (the catalogue is F05, M4).
- **Later in M3:** a C# fallback that lets modded fish with no `Data/AquariumFish` entry go in a tank. Vanilla refuses those fish without crashing. Testing it needs a fish mod installed, and none is installed now.

## Assets
| Asset | Where | Status |
|---|---|---|
| Tank sheet | ASSETS A2 `assets/furniture/tanks.png` (16×12 tiles) | ⬜ placeholder (glass frames see-through) |

## Data (Content Patcher)
- `Load` `Mods/BigDumbYak.HomeAquarium/Tanks` ← tanks.png.
- `EditData` `Data/Furniture`: 5 `fishtank` entries, tagged `homeaquarium_furniture homeaquarium_tank`. They're excluded from random shop stock.

| ID (`(F)…`) | Sprite | Footprint | Sprite index | Price |
|---|---|---|---|---|
| `BigDumbYak.HomeAquarium_SmallTank` | 2×3 | 2×1 | 0 | 1,000g |
| `…_MediumTank` | 3×3 | 3×1 | 4 | 2,500g |
| `…_LargeTank` | 4×3 | 4×1 | 48 | 5,000g |
| `…_WideTank` | 5×3 | 5×1 | 96 | 7,500g |
| `…_GrandTank` | 6×3 | 6×1 | 144 | 10,000g |

- `Data/Buildings` → `IndoorItems`: Large tank at (5,18) and Small tank at (13,18), with `Indestructible: false`. The tile is the tank's front-left footprint tile.

## Code (C#)
`ha_tanks` gives one of each tank. [Features/AquariumFallback.cs](../../src/HomeAquarium/Features/AquariumFallback.cs): every fish without a `Data/AquariumFish` entry gets `11/fish` (the Carp's tank sprite). Entries that mods add themselves are never overridden. Vanilla's `FishTankFurniture.CanBeDeposited` rejects fish without an entry (checked with Mono.Cecil).

## Test script
Preconditions: `AquaTest`, `dotnet build`, then restart the game. A `patch reload` doesn't reliably update `Data/Furniture` items you already own.

| # | Do | Expect |
|---|---|---|
| 1 | Launch the game and check the console | No red or yellow lines from either Home Aquarium part |
| 2 | Build a **new** aquarium (Robin or `ha_build`) and go in | Large tank at (5,18) and Small tank at (13,18), drawn as teal placeholder boxes |
| 3 | Enter an aquarium built **before** this change | No pre-placed tanks (they're only added when a building is built) |
| 4 | Click a pre-placed tank holding a fish | The fish goes in and swims, visible through the see-through glass |
| 5 | Add fish until the tank is full | The small tank holds fewer fish than the large one |
| 6 | Pick up an empty pre-placed tank and put it elsewhere | Works like vanilla furniture; it doesn't reappear in its old spot after a day |
| 7 | `ha_tanks`, then place all five | Each places with the right footprint and name, and holds fish |
| 8 | Hover a tank in your inventory | Its name shows, e.g. "Grand Aquarium Tank" |
| 9 | Put a hat on a fish that can wear one, and feed the tank | Same as a vanilla tank |
| 10 | Save, reload | Tanks and fish are still there |
| 11 | *(Test fish pack installed)* `ha_give (O)BigDumbYak.HATest_Guppy`, put it in a tank | Accepted. It swims using the generic (Carp) tank sprite. |
| 12 | Same with `(O)BigDumbYak.HATest_Mystery` | Accepted too |

## Stage log
- [x] 1 Spec'd — 2026-12-05 (pre-placed spots chosen; Q1 → stretch)
- [x] 2 Testable — 2026-12-06 run 3: steps 11–12 pass with the test fish pack (both test fish accepted into tanks; the tracker shows them as in a tank). Modded-fish fallback done. Run 2: all 10 steps pass, no console errors. Capacity matches vanilla by width (Small 1 fish, Large 3). Sea urchin wears a Santa hat. Still open: modded-fish fallback (needs a fish mod to test). Run 1: steps 1–2 pass (tanks pre-placed), step 3: existing aquariums do **not** get the tanks (expected). Tanks drew as error icons and adding a fish crashed (`minValue > maxValue` in `TankFish`), because the texture path used `/`, which splits the furniture fields. Fixed to `\`; rerun from step 2.
- [ ] 3 Art-final —
- [ ] 4 Done —
