# Decisions and open questions

Short records of *why* things are built the way they are. ✔ marks facts checked against your unpacked 1.6.15 content (`Content (unpacked)/`) or a successful build.

## Decisions

**D1. Two projects, one download.** `src/HomeAquarium` (C#) and `src/[CP] Home Aquarium` (Content Patcher). ModBuildConfig 4.4.0 bundles the CP pack into the same mod folder on build ✔. Art, maps and text stay in Content Patcher (hot-reloadable, easy to edit). C# only does what data can't.

**D2. Shared ID prefix `BigDumbYak.HomeAquarium`, hardcoded.** The CP pack does not use `{{ModId}}`, because that would give `BigDumbYak.HomeAquarium.CP` and break matching with the C# side. All shared IDs are listed in [src/HomeAquarium/Ids.cs](../src/HomeAquarium/Ids.cs).

**D3. The building is a `Data/Buildings` entry using the Shed's interior class.** `IndoorMapType: StardewValley.Shed`, the same value the vanilla Shed uses ✔. This gives furniture placement and per-room wallpaper and flooring for free. Your prototype map already has `WallIDs`/`FloorIDs` ✔. **Required:** the map must also contain a tilesheet with the ID `walls_and_floors`, as vanilla `Maps/Shed.tmx` does ✔. Without it the game crashes on entry. This was found in testing on 2026-12-04 and fixed.

**D4. Both floors live in one map.** A separate upstairs location would be *shared* by every aquarium on the farm. Keeping both floors in the building's own map means each aquarium has its own upstairs. *Updated 2026-12-05:* you chose walk-up stairs like the vanilla farmhouse (the upper floor is part of the same room, reached on foot), so no warp is needed. The warp-based stairs `TouchAction` (C#, in `ModEntry.cs`) stays available in case a future layout puts a floor out of walking reach.

**D5. Fish tanks are vanilla `fishtank` furniture with our own texture.** The vanilla Jungle Tank and CC Fish Tank already do this with a custom texture field ✔. Fish display, feeding, hats, rotation and pickup all come free. Any fish with a `Data/AquariumFish` entry swims in them, and vanilla has 72 entries ✔. **C# fallback (F03):** modded fish without an entry get a default one, so they still display.

**D6. Pre-placed tanks use `IndoorItems` with `Indestructible: false`.** This is the same mechanism as the Slime Hutch's movable incubator ✔. The player can move or remove them.

**D7. The catalogue is a `Data/Shops` shop filtered by a context tag, plus a little C# to open it.** This copies the Junimo Catalogue pattern (`PerItemCondition: ITEM_CONTEXT_TAG Target collection_junimo`) ✔. Vanilla opens catalogues by hardcoded furniture ID ✔, so our catalogue furniture needs a small click handler. No custom catalogue UI is needed; the vanilla shop menu does the work.

**D8. The bobber machine is the vanilla tile action `Action Bobbers`.** Willy's machine is a map tile with exactly this property (`Maps/FishShop.tmx`) ✔. That's zero code. A crafting or production variant moved to stretch goal S11.

**D9. Unlock = mail flag `BigDumbYak.HomeAquarium_Unlocked` + `BuildCondition`.** `PLAYER_HAS_MAIL` is used throughout vanilla data ✔. The dev config `UnlockMode=Always` removes the condition, so M1–M6 never wait on the questline.

**D10. The questline is built only from data.** `Data/TriggerActions` (`AddMail`) ✔ → `Data/Mail` → event → `Data/SpecialOrders`, whose reward type `Mail` with `MailReceived` sets the flag (vanilla Willy order does exactly this) ✔ → Robin's letter.

**D11. Placeholders first.** `tools/placeholders.json` fixes every sprite's position and size before any painting starts. Real art must keep those positions, or Claude updates the JSON and data together.

**D12. Seat overlays are a `<texture>Front` sheet.** When a farmer sits, the game draws the asset named after the furniture's texture plus `Front` over them. Vanilla's custom-texture chairs work this way: `JojaChair` uses `TileSheets\joja_furniture` and the game has `joja_furnitureFront`, a name that appears nowhere in the game code ✔. The front sheet keeps the main sheet's width and sprite positions, and only the frames that need an overlay have pixels ✔. Ours are `Mods/BigDumbYak.HomeAquarium/OfficeFront` (`officeFront.png`, the Office Chair back) and `.../DecorFront` (`decorFront.png`, the Viewing Bench back). Works in game ✔ (tested 2026-12-10).

## Open questions (to settle before or at the named feature's spec)

| # | Question | Default if you don't decide | Settle by |
|---|---|---|---|
| Q1 | Tabletop and wall-mounted tanks: vanilla `fishtank` furniture is floor-only. Worth C# for v1? | ✔ Decided 2026-12-05: stretch goal (S07) | F03 spec |
| Q2 | Unlock requirement | ✔ Decided 2026-12-06: fishing level 2 + 2 hearts with Willy (vanilla Willy has no 2-heart event). Then letter → Fish Shop cutscene → special order: 10 different species in 2 weeks | F09 spec |
| Q3 | Allow more than one aquarium per farm? | Yes (D4 makes it safe) | F01 |
| Q4 | Price and materials | 20,000g, 200 wood, 100 stone, 20 refined quartz | F01 |
| Q5 | Retire the prototype's Farm Cave replacement? | Yes (M0 step 1) | M0 |
| Q6 | Should the catalogue sell tanks for free, like vanilla catalogues, or at a price? | ✔ Decided 2026-12-06: free decor, priced tanks. The player places the catalogue, which is mailed when the first aquarium is built | F05 spec |
| Q7 | Legendary plaques: only buyable after catching that fish? | ✔ Decided 2026-12-06: yes, free once unlocked. Trophies at 25/50/75/100 % of species | F07 spec |
| Q8 | What if Willy's survey expires? | ✔ Decided 2026-12-06: Willy re-offers it by letter 7 days later, as often as needed (keeps the 2-week challenge instead of removing the timer) | F09 spec |
| Q9 | Multiplayer: species counted per player, order progress shared | ✔ Decided 2026-12-06: fine as is | F09 spec |
