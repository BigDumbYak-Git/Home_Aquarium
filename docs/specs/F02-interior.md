# F02 — Interior (two floors)

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M1 (prototype map) → M2 (final map) | Both (stairs = C#, already written) |

## Player story
Inside the aquarium I find a ground-floor gallery for tanks, and stairs up to an office and a trophy room. I can wallpaper and floor each room separately and place furniture anywhere, like in my farmhouse.

## Scope
- **In v1:** one TMX holding both floors side by side; three wall/floor regions; stairs both ways; door to the farm; lights; music.
- **Not in v1:** a basement, a built-in animated wall tank (optional art, A7).

## Assets
| Asset | Where | Status |
|---|---|---|
| Interior map | ASSETS B1 `assets/maps/interior.tmx` | 🟨 prototype (30×24, one floor) |
| Extra tiles (stairs, railing) | ASSETS A7 `assets/maps/aquarium_tiles.png` | — only if vanilla tiles aren't enough |

## How to build the map (your Tiled checklist)
1. Open `src/[CP] Home Aquarium/assets/maps/interior.tmx` in Tiled. The vanilla tilesheet PNGs sit next to it so Tiled can display them. They're git-ignored and aren't shipped, because SMAPI falls back to the game's own copies.
2. Widen the map so the upstairs fits to the right of the ground floor, with at least 2 columns of empty void between them. For example: ground floor 20×16 and upstairs 18×12, giving a map of about 42×16.
3. **Required tilesheet:** the map must keep a tilesheet named exactly `walls_and_floors` (image `walls_and_floors.png`). The game draws wallpaper and flooring from it, and crashes on entry without it (`map doesn't have required tile sheet 'walls_and_floors'`). If Tiled ever drops it because no tile uses it, re-add it via *Map → Add External Tileset / New Tileset*.
4. **Rooms (wallpaper and flooring):** this follows the vanilla rule, checked against `Shed.tmx` and `FarmHouse*.tmx`:
   - Map properties: `WallIDs` = `Gallery, Office, Trophy` and `FloorIDs` = `Gallery, Office, Trophy`. Optionally add a default after an ID, e.g. `Office 12`. That's what vanilla does with `Kitchen 22`.
   - **Walls are 3 tiles tall.** Rows 1 and 2 are `walls_and_floors` wall tiles on the **Back** layer. Row 3 is the wall's base, a `walls_and_floors` tile on the **Buildings** layer (it blocks walking), with a floor tile under it on Back.
   - Put the `WallID` tag on the **top row only** (on the hidden `Back` object layer, as a TileData object).
   - Floor tiles must be `walls_and_floors` floor tiles. Tag every one with `FloorID`, including the row under the wall base.
   - Tiles from any other tilesheet (e.g. `townInterior` wood walls) are **not** changed by wallpaper or flooring. The game still takes the item.
   - **Straight walls only.** Angled or diagonal walls can't be wallpapered: they keep whatever tiles you draw. Keep rooms rectangular (decided 2026-12-04 after testing the prototype).
   - To check the result, run `python tools/check-map.py <map.tmx>`. It checks every rule here, plus the door warp and whether every room can be reached. For a picture, run `pwsh tools/render-map.ps1 <map.tmx> out.png -Regions`: red = WallID tags, blue = FloorID tags.
5. **Stairs up:** on a ground-floor stairs tile, add the Back-layer tile property `TouchAction` = `BigDumbYak.HomeAquarium_Stairs X Y`. X,Y is the tile **just beside** the upstairs stairs-down tile; landing directly on a stairs tile would bounce you straight back.
6. **Stairs down:** the same, pointing to the tile just beside the ground-floor stairs.
7. **Door:** keep a `Warp` map property from the door tile to `Farm` (the prototype has `16 23 Farm 37 15`). The game rewrites the target to wherever the building is.
8. **Bobber machine (F08):** this is Willy's machine, 1 tile wide by 2 tall, from the vanilla tilesheet `townInterior_2` (add it in Tiled from `townInterior_2.png` next to the map; set the tilesheet's name to `townInterior_2`). **Top** = tile 1250 on the **Front** layer. **Bottom** = tile 1282 on the **Buildings** layer, directly below the top tile. On the bottom tile (Buildings object layer, as a TileData object) add the property `Action` = `Bobbers`. Tile numbers are Tiled's IDs within `townInterior_2` (row 39 col 2, and row 40 col 2, counting from 0).
9. Leave space for pre-placed tanks (F03 sets them via data, not in the map). Mark their spots for Claude in a comment or a screenshot.
10. Save, `dotnet build`, `patch reload BigDumbYak.HomeAquarium.CP`, then leave and re-enter the building.

## Data (Content Patcher)
`Load` `Maps/BigDumbYak.HomeAquarium_Interior` ← `assets/maps/interior.tmx` (already in `content.json`).

## Code (C#)
`GameLocation.RegisterTouchAction("BigDumbYak.HomeAquarium_Stairs", …)` warps within the same building instance ([ModEntry.cs](../../src/HomeAquarium/ModEntry.cs)). It logs a warning if the X Y arguments are malformed.

## Open questions
- [ ] Final room sizes, and whether the trophy room is its own room or a corner of the office.
- [x] Room shape → *rectangular, no angled walls (they can't be wallpapered)*
- [ ] Music: keep `communityCenter`, or go silent with ambient sound later (M8)?

## Test script
| # | Do | Expect |
|---|---|---|
| 1 | Enter the building | You spawn at the door, and the map renders with no missing-tile errors in the log |
| 2 | Step on the stairs-up tile | Fade, then you're upstairs, beside the stairs-down tile, not on it |
| 3 | Step on the stairs-down tile | Back on the ground floor, beside the stairs |
| 4 | Wallpaper the Gallery | Only the Gallery walls change |
| 5 | Wallpaper and floor the Office and Trophy room separately | Each room changes independently |
| 6 | Place furniture upstairs, save, reload | Still there |
| 7 | Build a 2nd aquarium (`ha_build`), go upstairs in each, place different furniture | Each upstairs is independent |
| 8 | Click the bobber machine tile (F08) | The vanilla bobber-style menu opens |
| 9 | Check the log | No warnings from `Home Aquarium` |

## Stage log
- [x] 1 Spec'd — 2026-12-03
- [x] 2 Testable — 2026-12-05: the map uses walk-up stairs. Rooms: Upper, Main, Lower and Office (Lower has floor only and shares Main's wall). Wallpaper and flooring tested in Upper, Main and Office; vanilla fish tanks placed and stocked. Lower floor and step rows tested OK. A 2nd aquarium has its own separate interior ✔. Bobber machine (F08) at office (28,22–24) opens the vanilla bobber menu; you may move it later. No console errors. *Note:* when adding a tilesheet in Tiled, use New Tileset with "Embed in map"; Replace Tileset renumbers the map's tiles.
- [ ] 3 Art-final —
- [ ] 4 Done —
