# Feature board

Stages: 0 Idea → 1 Spec'd → 2 Testable → 3 Art-final → 4 Done (definitions in [ROADMAP.md](ROADMAP.md#1-the-stage-gates)).
Route: **Data** = Content Patcher JSON only · **C#** = needs SMAPI code · **Both**.

| ID | Feature | Milestone | Route | Stage | Spec | Art needed |
|---|---|---|---|---|---|---|
| F01 | Building (Robin, placement, exterior) | M1 | Data (+ C# dev commands) | **2 Testable** ✔ 2026-12-05 | [F01](specs/F01-building.md) | A1 |
| F02 | Interior: two floors, rooms, stairs | M1–M2 | Both (walk-up stairs, no C# needed) | **2 Testable** ✔ 2026-12-05 | [F02](specs/F02-interior.md) | B1, A7 |
| F03 | Fish tanks (5 sizes, pre-placed, modded fish) | M3 | Both | **2 Testable** ✔ 2026-12-06 | [F03](specs/F03-tanks.md) | A2 |
| F04 | Aquarium decor (~20 items) | M4 | Data | **2 Testable** ✔ 2026-12-06 | [F04](specs/F04-decor.md) | A3, A4 |
| F05 | Aquarium Catalogue | M4 | Both (shop = data, open-on-click = C#) | **2 Testable** ✔ 2026-12-06 | [F05](specs/F05-catalogue.md) | A4 |
| F06 | Fish-tracking computer | M5 | C# | **2 Testable** ✔ 2026-12-06 | [F06](specs/F06-computer.md) | A4, A6 |
| F07 | Trophy room (plaques, trophies) | M6 | Data (+ C# query) | **2 Testable** ✔ 2026-12-06 | [F07](specs/F07-trophies.md) | A5 |
| F08 | Bobber machine | M2 | Data (map tile `Action Bobbers`) | **2 Testable** ✔ 2026-12-05 | — | none (vanilla tiles) |
| F09 | Willy questline (unlock) | M7 | Data (+ C# species counter) | **2 Testable** | [F09](specs/F09-questline.md) | text only (D) |
| F10 | Polish and release | M8 | Both | 0 Idea | — | E |

## Stretch (post-1.0, Stage 0)
| ID | Idea | Likely route |
|---|---|---|
| S01 | Saltwater tanks with special rules | C# |
| S02 | Breeding tanks | C# |
| S03 | Fish feeding / swim behaviour | C# |
| S04 | Villagers visit the aquarium | Data (NPC schedules) + C# |
| S05 | Photo mode | C# |
| S06 | Seasonal aquarium events | Data |
| S07 | Tabletop and wall-mounted tanks, plus the blank "taxidermy" plaque that shows any caught fish (same drawing code) | C# |
| S08 | Auto "first catch" display | C# |
| S09 | Underwater wallpaper and flooring pack | Data |
| S10 | Animated decor (bubbles, plants) | C# |
| S11 | Bobber crafting machine (bait → bobbers) | C# |
| S12 | Compatibility with the large community Aquarium mod | Both |
| S13 | Tackle Box that can hold unlimited bobbers and bait similar to the Dressers, but specific to fishing stuff
