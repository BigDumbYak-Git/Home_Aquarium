# F04: Aquarium decor

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M4 | Data |

## Player story
From the Aquarium Catalogue I can pick up aquarium-themed decor for free and furnish the gallery and office with it.

## Scope
- **In v1:** 16 decor items (`decor.png`) and 5 office items (`office.png`). All are tagged `homeaquarium_decor`, so the catalogue lists them for free (F05).
- **Not in v1:** animated decor (S10). Every item has one facing except the Office Chair and Viewing Bench (4 ways) and the two rugs (2 ways), all added 2026-12-10.

## Assets
| Asset | Where | Status |
|---|---|---|
| Decor sheet | ASSETS A3 `assets/furniture/decor.png` (16×8 tiles) | ⬜ placeholder, re-laid out 2026-12-06 for lit/night frames |
| Office sheet | ASSETS A4 `assets/furniture/office.png` (16×4 tiles) | ✅ final art (+ `officeFront.png` seat overlay) |

Layout rule (checked against vanilla `furniture.png`): a **lamp or sconce** needs its **lit** frame directly to the right of the "off" frame. A **window** needs its **night** frame directly to the right of its day frame. Positions are listed in `tools/placeholders.json`.

## Data (Content Patcher)
`Load` the `Mods/BigDumbYak.HomeAquarium/Decor` and `/Office` textures. `EditData` `Data/Furniture` gets 21 entries (`BigDumbYak.HomeAquarium_<Name>`). Prices of 500–1,500g apply only if the items are ever sold outside the catalogue.

| Item | Type | Sprite → footprint | Notes |
|---|---|---|---|
| Coral Display, Bubble Column, Kelp Planter, Filter Unit, Pump Unit, Diving Helmet, Anchor Statue, Filing Cabinet | decor | 1×2 → 1×1 | |
| Fish Food Shelf | decor | 2×2 → 2×1 | |
| Aquarium Lamp | lamp | 1×2 → 1×1 | light at night |
| Aquarium Sconce | sconce | 1×1, wall | light at night |
| Porthole Window | window | 1×2, wall | day/night frames |
| Viewing Bench | bench | 2×2 → 2×1, 4 rotations | sittable, seat overlay in `decorFront.png` |
| Office Chair | chair | 1×2 → 1×1, 4 rotations | sittable |
| Wave Rug, Sand Rug | rug | 3×2 → 3×2, 2 rotations | |
| Fish Chart Poster, Whiteboard | painting | 2×2, wall | |
| Fishing Net | painting | 2×1, wall | |
| Research Desk | table | 3×2 → 3×1 | items can go on it |
| Specimen Shelf | bookcase | 2×3 → 2×1 | |

## Test script
Preconditions: `dotnet build`, then **restart** the game. Get a catalogue (F05) or use `ha_catalogue`.

| # | Do | Expect |
|---|---|---|
| 1 | Load the save and check the console | No red or yellow lines from Home Aquarium |
| 2 | Take one of every decor item from the catalogue | 21 items, all free, each with a readable name |
| 3 | Place the floor items | Each shows its own coloured placeholder box at the right size |
| 4 | Place the Porthole Window, Sconce, Fish Chart Poster, Whiteboard and Fishing Net | They only go on walls |
| 5 | Wait until evening (or `debug time 2000`) | The lamp and sconce switch to their **LIT** box and give light. The window switches to its **NIGHT** box. Nothing shows a neighbouring item's box. |
| 6 | Sit on the bench and the chair | You sit, and no stray box is drawn over you |
| 7 | Put an item on the Research Desk | It sits on top, like a vanilla table |
| 8 | Save, reload | Everything is still there |

## Stage log
- [x] 1 Spec'd — 2026-12-06
- [x] 2 Testable — 2026-12-06: all 8 steps pass, no console errors (lit/night frames, sitting, desk, save/reload all OK).
- [ ] 3 Art-final —
- [ ] 4 Done —
