# Asset list

Everything that has to be **made** for v1.0, grouped by who makes it. Exact pixel positions for every sprite are in [tools/placeholders.json](../tools/placeholders.json), which is the source of truth. Run `pwsh tools/make-placeholders.ps1` to (re)create any sheet that doesn't exist yet.

**Size rules (Stardew):** 1 tile = 16×16 px. Furniture sprites are often taller than the space they block. For example, a lamp is drawn 1×2 tiles but only blocks 1×1. That's the *sprite* vs. *bounding box* columns below.

Status key: ⬜ placeholder only · 🟨 in progress · ✅ final art

---

## A. Tilesheets (art you paint)

### A1. `assets/buildings/exterior.png` — building exterior (F01)
| Sprite | Sprite size | Pixels | Notes | Status |
|---|---|---|---|---|
| Aquarium exterior | 7×8 tiles | 112×128 | The bottom 7×3 tiles are the footprint on the farm, and the door sits at footprint tile (3,2). Everything above that is roof and walls. Same canvas size as the vanilla Shed (`Content (unpacked)/Buildings/Shed.png`), so trace over that for proportions. | ⬜ |
| *(M8, optional)* Spring, summer, fall and winter variants | 7×8 each | 112×128 | Separate files `exterior_spring.png` etc. (Home Spa used this pattern) | — |

### A2. `assets/furniture/tanks.png` — fish tanks (F03)
Vanilla `fishtank` furniture. **Each tank is two frames side by side**: the tank itself (water, sand, frame), then the **front-glass overlay** drawn over the fish. Look at vanilla `TileSheets/furniture_2.png` (the Jungle Tank at x=112, y=208) for the exact style. The game decides how many fish fit from the tank's width. **The glass frame is drawn over the fish**, so paint it mostly transparent (reflections and the frame edge only).

| Tank | Sprite (each frame) | Blocks | Frames at (tile x,y) | Pre-placed? | Status |
|---|---|---|---|---|---|
| Small | 2×3 | 2×1 | tank (0,0), glass (2,0) | yes ×1, at (13,18) | ⬜ |
| Medium | 3×3 | 3×1 | (4,0), (7,0) | no | ⬜ |
| Large | 4×3 | 4×1 | (0,3), (4,3) | yes ×1, at (5,18) | ⬜ |
| Wide | 5×3 | 5×1 | (0,6), (5,6) | no | ⬜ |
| Grand | 6×3 | 6×1 | (0,9), (6,9) | no | ⬜ |

*Stretch (needs C#, see DECISIONS Q1):* tabletop tank (1×2) and wall tank.

### A3. `assets/furniture/decor.png` — aquarium decor (F04)
Positions are in `tools/placeholders.json` (re-laid out 2026-12-06, and again 2026-12-10 for rotations). **The Aquarium lamp and Wall sconce need a second, LIT frame directly to their right. The Porthole window needs a NIGHT frame directly to its right.** This is the same as vanilla `furniture.png`. **The Viewing bench turns 4 ways and the rugs turn 2 ways** (see their rows). The game mirrors the bench side frame for the left facing.

**A3 seat overlay: `assets/furniture/decorFront.png`.** Same 256×128 layout as `decor.png`, transparent except the bench **back** frame at (3,2). When you paint the bench back, copy it here too (DECISIONS D12).

| Item | Furniture type | Sprite | Blocks | Status |
|---|---|---|---|---|
| Coral display | decor | 1×2 | 1×1 | ⬜ |
| Bubble column | decor | 1×2 | 1×1 | ⬜ |
| Kelp planter | decor | 1×2 | 1×1 | ⬜ |
| Aquarium lamp | lamp (gives light) | 1×2 | 1×1 | ⬜ |
| Filter unit | decor | 1×2 | 1×1 | ⬜ |
| Pump unit | decor | 1×2 | 1×1 | ⬜ |
| Fish food shelf | decor | 2×2 | 2×1 | ⬜ |
| Diving helmet | decor | 1×2 | 1×1 | ⬜ |
| Anchor statue | decor | 1×2 | 1×1 | ⬜ |
| Viewing bench (front, side, back) | bench (sittable), 4 rotations | front 2×2, side 1×3, back 2×2 | 2×1 (turned 1×2) | ⬜ |
| Wall sconce | sconce (wall, light) | 1×1 | — | ⬜ |
| Fishing net | painting (wall) | 2×1 | — | ⬜ |
| Wave rug (+ turned frame) | rug, 2 rotations | 3×2, turned 2×3 | 3×2 (turned 2×3) | ⬜ |
| Sand rug (+ turned frame) | rug, 2 rotations | 3×2, turned 2×3 | 3×2 (turned 2×3) | ⬜ |
| Fish chart poster | painting (wall) | 2×2 | — | ⬜ |
| Porthole window | window (wall, light) | 1×2 | — | ⬜ |

### A4. `assets/furniture/office.png` — office (F05, F06)
| Item | Type | Sprite | Blocks | Feature | Status |
|---|---|---|---|---|---|
| Aquarium Catalogue | decor (C# opens shop) | 1×2 | 1×1 | F05 | ✅ |
| Fish computer | decor (C# opens menu) | 2×2 | 2×1 | F06 | ✅ |
| Research desk | table | 3×2 | 3×1 | F04 | ✅ |
| Specimen shelf | bookcase | 2×3 | 2×1 | F04 | ✅ |
| Filing cabinet | decor | 1×2 | 1×1 | F04 | ✅ |
| Office chair (front, right, back; game mirrors right for left) | chair, 4 rotations | 3 frames of 1×2 | 1×1 | F04 | ✅ |
| Whiteboard | painting (wall) | 2×2 | — | F04 | ✅ |

**A4 seat overlay: `assets/furniture/officeFront.png`.** Same 256×64 layout as `office.png`, transparent except the Office Chair **back** frame at (11,0), which the game draws over a seated farmer (DECISIONS D12). If you repaint the chair back, copy it here too. Optional: put a side overlay at (10,0) if the armrest should cover the farmer when they sit facing sideways.

### A5. `assets/furniture/trophies.png` — trophy room (F07)
| Item | Type | Sprite | Status |
|---|---|---|---|
| Plaques: Crimsonfish, Angler, Legend, Glacierfish, Mutant Carp | painting (wall) | 2×1 each | ⬜ |
| Plaques: Son of Crimsonfish, Ms. Angler, Legend II, Glacierfish Jr., Radioactive Carp | painting (wall) | 2×1 each | ⬜ |
| Trophies: bronze, silver, gold, iridium (perfect-catch milestones) | decor | 1×2 each, blocks 1×1 | ⬜ |
| Blank plaque (stretch: C# draws the fish on it) | painting (wall) | 2×1 | ⬜ |

Tip: draw the fish on each plaque by tracing its sprite from vanilla `Maps/springobjects.png`.

### A6. `assets/ui/computer.png` — fish computer screen (F06) *(added in M5)*
| Sprite | Size (px) | Notes |
|---|---|---|
| Screen frame / bezel | about 300×200, 9-slice friendly | The menu draws it at 4× scale. A CRT or monitor look. |
| "Caught" badge, "missing ?" badge, "available today" star | 8×8 or 16×16 | |

Season and weather icons are **reused** from vanilla `LooseSprites/Cursors`. No need to draw them.

### A7. Interior map tilesheet — `assets/maps/aquarium_tiles.png` (F02)
Only needed for things vanilla tilesheets don't have. Start with vanilla `townInterior` (your prototype already uses it), and add custom tiles only when you miss something.

| Tile group | Notes |
|---|---|
| Built-in wall aquarium (optional) | Non-movable "window into a big tank" for the ground-floor back wall. Use 4-frame animated water. |
| Stairs up / stairs down | 1–2 tiles wide. These tiles carry the stairs `TouchAction`. |
| Mezzanine railing and upper floor edge | Shows the upstairs area as a raised floor. |
| Reception or info desk, signage | Optional flavour. |

---

## B. Maps (made in Tiled)

### B1. `assets/maps/interior.tmx` — the building interior (F02)
Currently your prototype (30×24, one floor). M2 turns it into:

```
+------------------------------+ +-----------------------+
|  GROUND FLOOR: Gallery       | |  UPSTAIRS             |
|  - tank walls, open floor    | |  Office  | Trophy room|
|  - stairs up (TouchAction) ----->  stairs down        |
|  - door (bottom) to farm     | |  computer, catalogue, |
+------------------------------+ |  bobber machine       |
                                 +-----------------------+
   Both floors in ONE map, side by side, with black void between them.
```

Required properties (details in [specs/F02-interior.md](specs/F02-interior.md)):

| Where | Property | Value / example |
|---|---|---|
| Map | `WallIDs` | `Gallery, Office, Trophy` (one region per room, each can be wallpapered separately) |
| Map | `FloorIDs` | `Gallery, Office, Trophy` |
| Map | `Warp` | `<doorX> <doorY> Farm 0 0` (the game fixes the target to your building's door) |
| Map | `Light`, `AmbientLight`, `Music` | Already set in the prototype |
| Back-layer tiles | `WallID` / `FloorID` | Paint each room's tiles with its region ID |
| Stairs tile (Back) | `TouchAction` | `BigDumbYak.HomeAquarium_Stairs <X> <Y>` (lands the player at X,Y on the other floor) |
| Bobber machine tile (Buildings) | `Action` | `Bobbers` |

Pre-placed furniture is **not** painted into the map. It goes in the building data (`IndoorItems`), so the player can move it.

---

## C. Vanilla assets reused (nothing to make)

| Asset | Used for |
|---|---|
| `Maps/townInterior`, `townInterior_2` | Walls, floors, doors, windows in the interior |
| Bobber machine tiles from `Maps/FishShop` | The F08 bobber machine (copy the tiles from the Fish Shop map's tilesheet) |
| `LooseSprites/AquariumFish` and `Data/AquariumFish` | Fish swimming in tanks (vanilla handles it) |
| `Maps/springobjects` | Fish icons in the computer menu |
| `LooseSprites/Cursors` | Season, weather and clock icons in the computer menu |

## D. Writing (text you write; Claude puts it in `i18n/default.json`)

| Text | Count | Feature |
|---|---|---|
| Building name + description | 1 | F01 |
| Furniture names (+ optional descriptions) | ~45 | F03–F07 |
| Letter from Willy: "come see me" | 1 | F09 |
| Event at the Fish Shop: Willy explains the research aquarium | 1 script, ~10–20 lines | F09 |
| Special order: title, description, objective text | 1 | F09 |
| Letter from Robin: "blueprint ready" | 1 | F09 |
| Computer menu labels | ~15 short strings | F06 |
| Nexus page description and images | 1 | F10 |

## E. Optional, M8 polish

- Ambient bubble sound (`.ogg`, via `Data/AudioChanges`)
- Light glow on tanks (C#), animated bubble tiles in the map
- Seasonal exterior skins (A1)
