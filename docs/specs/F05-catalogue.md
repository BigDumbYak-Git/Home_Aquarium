# F05: Aquarium Catalogue

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M4 | Both (shop and mail = data, open-on-click = C#) |

## Player story
When my first aquarium is finished, Willy mails me an Aquarium Catalogue. I place it wherever I like and right-click it to get decor for free and tanks at their price.

## Scope
- **In v1:** catalogue furniture, a `Data/Shops` shop, a letter with the catalogue attached when an aquarium is built.
- **Decisions (2026-12-06):** free decor, priced tanks (Q6). The player places the catalogue (it's not pre-placed). It arrives by mail after the first aquarium is built.
- **Replacement:** Willy sells the catalogue for 20,000g once you've had the letter (decided 2026-12-06).

## Assets
| Asset | Where | Status |
|---|---|---|
| Catalogue sprite | ASSETS A4 `office.png` (0,0), 1×2 | ⬜ placeholder |

## Data (Content Patcher)
- `Data/Furniture` → `BigDumbYak.HomeAquarium_Catalogue` (decor, 1×2 → 1×1, tag `homeaquarium_catalogue`).
- `Data/Shops` → `BigDumbYak.HomeAquarium_Catalogue`: `ALL_ITEMS (F)` filtered by tag. `homeaquarium_decor` costs 0; `homeaquarium_tank` costs the tank's own price (1,000–10,000g).
- `Data/Mail` → `BigDumbYak.HomeAquarium_Catalogue`, a letter from Willy with the catalogue attached.
- `Data/Buildings` → `AddMailOnBuild: [ "BigDumbYak.HomeAquarium_Catalogue" ]`. The letter arrives **immediately**, not the next morning.
- `Data/Shops` → `FishShop` `Items` + `BigDumbYak.HomeAquarium_Catalogue` at 20,000g, after the letter.

## Code (C#)
[Features/Catalogue.cs](../../src/HomeAquarium/Features/Catalogue.cs): an action-button press on a catalogue (its footprint or the sprite above it, within one tile of the player) opens the shop. Dev command `ha_catalogue`.

## Open questions
- [x] Replacement catalogue if lost → *Willy's shop, 20,000g, condition `PLAYER_HAS_MAIL Current BigDumbYak.HomeAquarium_Catalogue Any`*

## Test script
Preconditions: `dotnet build`, then **restart** the game.

| # | Do | Expect |
|---|---|---|
| 1 | Build a **new** aquarium (Robin or `ha_build`) | A letter from Willy arrives right away, with the catalogue attached |
| 2 | Place the catalogue anywhere (farmhouse or aquarium) and right-click it | The shop opens, listing 21 decor items at 0g and 5 tanks at their prices |
| 3 | Right-click the top half of the catalogue | Also opens the shop |
| 4 | Right-click it from 3+ tiles away | Nothing happens (same as vanilla catalogues) |
| 5 | Buy a decor item and a tank | Decor is free; the tank costs its price |
| 6 | Left-click the catalogue | You pick it up like any furniture (the shop doesn't open) |
| 7 | Build a **second** aquarium, sleep | No second letter |
| 8 | Check the log | No warnings from Home Aquarium |
| 9 | On a save that has had the letter, visit Willy's shop | Aquarium Catalogue listed at 20,000g |
| 10 | On a save that hasn't (new save, or `ha_mail remove BigDumbYak.HomeAquarium_Catalogue`, then re-enter the shop) | Not listed |

## Stage log
- [x] 1 Spec'd — 2026-12-06
- [x] 2 Testable — 2026-12-06: all 10 steps pass. Steps 1–8 passed first. The letter arrives immediately on build (accepted). Step 9 passes (Willy sells it at 20,000g). Step 10: `debug removeMail` doesn't exist, so `ha_mail` was added; with the letter removed, Willy no longer lists it ✔.
- [ ] 3 Art-final —
- [ ] 4 Done —
