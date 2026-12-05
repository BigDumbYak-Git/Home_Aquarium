# Roadmap and workflow

This is the plan for taking Home Aquarium from an idea to a finished release, one testable piece at a time.

- **Feature status**: [FEATURES.md](FEATURES.md)
- **Every asset to make**: [ASSETS.md](ASSETS.md)
- **How to test**: [TESTING.md](TESTING.md)
- **Why things are built the way they are**: [DECISIONS.md](DECISIONS.md)
- **Per-feature specs**: [specs/](specs/)

Target: SMAPI 4.5.2, Stardew Valley 1.6.15, Content Patcher 2.9.0, Windows.

---

## 1. The stage gates

Every feature (F01–F10) moves through the same five stages. A feature may not move right until its exit check passes. This keeps the mod loading and playable at every step, even when most of it isn't finished.

| Stage | Name | What exists | Exit check (gate) | Who |
|---|---|---|---|---|
| 0 | **Idea** | A line in [FEATURES.md](FEATURES.md) | You decide it is in scope for v1 | You |
| 1 | **Spec'd** | `docs/specs/Fxx-name.md` from the [template](specs/_TEMPLATE.md): player story, assets, data/code, test script | You have answered the spec's open questions | Claude drafts, you approve |
| 2 | **Testable** | Data and code wired up, using **placeholder art** (`tools/make-placeholders.ps1`) | The spec's in-game test script passes, and the SMAPI log has no errors or warnings from our mods | Claude builds, you play the test |
| 3 | **Art-final** | Real sprites and maps replace placeholders at the same positions | Test script passes again, and it looks right in game | You paint, Claude rewires if sizes change |
| 4 | **Done** | All text in `i18n`, edge cases handled, multiplayer checked, changelog line | Multiplayer and edge-case checks in the spec pass | Both |

**Rule of thumb:** art never blocks code, and code never blocks art. The placeholder sheet pins down every sprite's position and size first. Then you can paint at your own pace while features keep moving.

## 2. Who does what

| You (creative and in-game) | Claude (technical) |
|---|---|
| Pixel art: building, tanks, decor, office, trophies, UI frame | All Content Patcher JSON (`content.json`, i18n) |
| Maps in Tiled (you already use Tiled 1.11) | All C# (SMAPI mod) |
| Writing: Willy and Robin letters, event dialogue, item names | Spec drafts and test scripts |
| Playtesting each test script and sending the SMAPI log | Reading logs, fixing errors |
| Design decisions (prices, quest requirements, scope) | Tools (placeholders, checks), keeping docs current |

## 3. The daily loop

1. Pick the next feature in the current milestone from [FEATURES.md](FEATURES.md).
2. If it's at Stage 0, ask Claude: *"Spec F03"*. Then review the spec and answer its open questions.
3. Ask Claude: *"Make F03 testable"*. Claude adds the data and code, regenerates placeholders, and builds.
4. Run the game, load your test save, and follow the test script in the spec ([TESTING.md](TESTING.md)).
5. Paste failures and the SMAPI log into chat. Repeat until it passes, then tick the stage in FEATURES.md.
6. Commit. Use one commit per stage change, e.g. `F03: Stage 2 Testable`.

**Content Patcher changes** (JSON, TMX, PNG) reload live: type `patch reload BigDumbYak.HomeAquarium.CP` in the SMAPI console.
**C# changes** need a game restart.

---

## 4. Milestones

Milestones are ordered by dependency. Each one ends with something you can walk around in game. This order differs slightly from the README's phases: the bobber machine moves up (it needs no code), and the questline moves near the end (until then, a dev switch unlocks the building).

### M0 — Foundation *(mostly done)*
**Goal:** the repo builds, deploys, and loads in game.

Done by Claude:
- [x] Repo layout: `src/HomeAquarium` (C# mod) and `src/[CP] Home Aquarium` (content pack), bundled by one build.
- [x] C# mod compiles against your installed game and SMAPI (`dotnet build`).
- [x] Dev console commands: `ha_status`, `ha_unlock`, `ha_relock`, `ha_build`, `ha_gsq`.
- [x] Placeholder art tool: `tools/make-placeholders.ps1` reads `tools/placeholders.json`.
- [x] Your prototype interior (`Mods/Home Aquarium/assets/Home_Aquarium.tmx`) is copied into the pack as `assets/maps/interior.tmx`.

Your steps:
1. **Back up and move the old prototype out of Mods.** Move `Stardew Valley/Mods/Home Aquarium` to somewhere outside `Mods` (e.g. `Desktop/HomeAquarium-prototype`). It uses the same UniqueID as the new mod, and it replaces the Farm Cave map.
2. In [src/HomeAquarium/HomeAquarium.csproj](../src/HomeAquarium/HomeAquarium.csproj), set `<EnableModDeploy>true</EnableModDeploy>`. From then on, `dotnet build` installs both projects into `Mods/Home Aquarium/`.
3. Run `dotnet build` in the repo folder.
4. Create a **test save** named `AquaTest` (any farm type, Standard farm is easiest). Keep it separate from your real playthrough. See [TESTING.md](TESTING.md).
5. Commit.

**Exit gate:** SMAPI loads `Home Aquarium` and `[CP] Home Aquarium` with no errors. `ha_status` works in the console.

### M1 — Building shell (F01, F02 with the prototype map)
**Goal:** buy the building from Robin, see it on the farm, walk in and out.

- Claude: done. `content.json` already defines the building, the dev unlock and instant build, and loads your prototype map as the interior.
- You: run the F01 test script in [specs/F01-building.md](specs/F01-building.md). Then paint the exterior (`assets/buildings/exterior.png`, 112×128 px) when you're ready. That can happen any time; it doesn't block M2.

**Exit gate:** F01 test passes. The building can be bought at Robin's, placed, entered, exited, and moved, and it survives save/load.

### M2 — The interior (F02, F08)
**Goal:** the real two-floor layout, with rooms you can wallpaper separately, working stairs, and the bobber machine.

- You: redesign `interior.tmx` in Tiled per [specs/F02-interior.md](specs/F02-interior.md): ground-floor gallery, upstairs office and trophy room, stairs tiles, wall and floor regions.
- Claude: review your TMX properties, then test stairs, regions and warps. The stairs code is already written.
- F08 bobber machine: add the tile property `Action Bobbers` to one tile in the office. No code needed; this is the same action Willy's machine uses.

**Exit gate:** F02 and F08 tests pass.

### M3 — Fish tanks (F03)
**Goal:** five tank sizes as real furniture that holds fish, including modded fish. Some come pre-placed but can be moved.

- Claude: tank entries in `Data/Furniture` (vanilla `fishtank` type, so fish display, feeding and rotation come free). Pre-placed tanks via the building's `IndoorItems`. C# fallback that gives any fish without `Data/AquariumFish` data a default swim sprite, so modded fish don't break.
- You: paint `assets/furniture/tanks.png`. Each tank needs two frames: the tank, then its front glass.
- Decide: tank sizes, prices, and which tanks come pre-placed.

**Exit gate:** F03 test passes, including putting a modded fish in a tank (if you have a fish mod installed for testing).

### M4 — Decor and the Aquarium Catalogue (F04, F05)
**Goal:** about 16 aquarium decor items, sold free from a catalogue in the office.

- Claude: decor entries in `Data/Furniture`, tagged `homeaquarium_furniture`. A `Data/Shops` catalogue that filters by that tag, the same way the Junimo catalogue works. About 30 lines of C# so that clicking the catalogue furniture opens the shop, because vanilla hardcodes catalogue IDs.
- You: paint `decor.png` and the catalogue sprite in `office.png`.

**Exit gate:** F04 and F05 tests pass.

### M5 — Fish-tracking computer (F06)
**Goal:** click the computer to see every fish, caught or missing, with where and when to catch it, including modded fish.

- Claude: the largest C# piece. A custom menu that reads `Data/Fish`, `Data/Locations` and `Data/Objects` at runtime, so modded fish show up automatically. Filters: missing only, available today.
- You: paint the computer furniture and approve a menu mock-up. Claude provides an ASCII or HTML mock-up first, then the screen frame art.

**Exit gate:** F06 test passes, and the data matches the wiki for 5 spot-checked fish.

### M6 — Trophy room (F07)
**Goal:** legendary plaques and catch trophies to display.

- v1 (data only): 10 legendary plaques plus 4 trophies as wall and floor furniture, sold in the catalogue only after you've caught that legendary.
- Stretch (C#): a generic plaque that draws your first catch of any species.
- You: paint `trophies.png`.

**Exit gate:** F07 test passes.

### M7 — Willy's questline (F09)
**Goal:** replace the dev unlock with the real story.

The chain is all data, with no code:
1. Trigger: fishing level and fish caught → Willy sends a letter.
2. Event at the Fish Shop → Willy gives a special order.
3. Special order done → reward sets the mail flag `BigDumbYak.HomeAquarium_Unlocked`.
4. Robin sends a letter, and the building appears in her menu.

- You: write the letters, the event dialogue and the special order text, and decide the requirements.
- Claude: wire `Data/TriggerActions`, `Data/Mail`, `Data/Events/FishShop` and `Data/SpecialOrders`. Then change the default `UnlockMode` to `Quest`.

**Exit gate:** F09 test passes on a fresh save, with `UnlockMode=Quest`.

### M8 — Polish and release (F10)
- Seasonal exterior skins (optional art), tank lighting, ambient sound, Generic Mod Config Menu entries.
- Translations template (you did ten languages for Home Spa; same process).
- Compatibility pass: a CP fish mod, a big aquarium mod, multiplayer with 2 players.
- Release build (`EnableModZip`), Nexus page, `UpdateKeys`, v1.0.0.

**Exit gate:** clean log on a fresh save, a full playthrough of the questline, and a multiplayer smoke test.

---

## 5. Stretch goals (after 1.0)

These come from the README. Each one starts at Stage 0 in [FEATURES.md](FEATURES.md) and goes through the same gates.

Saltwater tanks, breeding tanks, fish feeding behaviour, villager visitors, photo mode, seasonal events, tabletop and wall tanks (these need C#, see DECISIONS Q1), animated decor, a wallpaper and flooring pack, a bobber crafting machine.
