# Home_Aquarium
A buildable aquarium building for your farm. Keep all your fish happy and healthy.

Stardew Valley – Farm Aquarium Building Mod
A Stardew Valley content + SMAPI mod that adds a custom aquarium building to the player’s farm. This building acts as a personal fish museum, trophy hall, and research center — complete with customizable rooms, movable fishtanks, a fish‑tracking computer, and a specialized aquarium furniture catalog.

This project aims to create a compact, functional, and customizable alternative to the large community Aquarium mod, focusing on player creativity and integration with modded fish.

🎯 Project Goals
Core Concept
Add a shed‑sized, two‑floor aquarium building that the farmer can construct after completing a special quest for Willy. Inside, players can:

Display fish in movable fishtanks

Track missing fish using an in‑game computer

Decorate the space with aquarium‑themed furniture

Show off legendary catches in a trophy room

Use a bobber machine similar to Willy’s

The building should feel like a functional research space, not just decoration.

📦 Planned Features
1. Custom Farm Building
Shed‑type footprint

Two floors (main display + upstairs office/trophy room)

Fully placeable on the farm

Unlocks via a Willy questline

2. Farmhouse‑Style Interior
Multiple rooms with independent wallpaper/flooring

Full furniture placement support

Movable pre‑placed fishtanks

Customizable layout similar to the farmhouse

3. Fishtanks as Furniture
Tanks of various sizes (tabletop, wall, floor)

Tanks behave like furniture: placeable, rotatable, removable

Support for modded fish (Json Assets, CP fish, etc.)

Fish displayed visually inside tanks

4. Aquarium Furniture Catalog
A custom furniture catalogue placed in the office that allows players to “order”:

Fishtanks

Aquarium decorations

Lighting

Bubble columns

Coral displays

Utility items (filters, pumps, etc.)

The bobber machine (optional)

Functions similarly to the vanilla Furniture Catalogue.

5. Fish‑Tracking Computer
A computer terminal in the office that shows:

Fish caught vs. missing

Seasons, weather, time, and location for each fish

Support for modded fish

Optional: highlight fish available today

6. Trophy Room
Legendary fish plaques

Perfect catch trophies

Optional: automatic display of “first catch” of each species

7. Bobber Machine
A machine similar to Willy’s

Produces random bobbers or lets players craft them

Optional: requires bait or materials

🧩 Technical Components
Content Packs
TMX map for building interior

Tilesheets for tanks, decorations, and office items

Furniture JSONs for all fishtanks and decor

Building blueprint for Robin’s shop (after quest unlock)

SMAPI Code
Custom building logic

Fish‑tracking menu

Catalog UI

Tank behavior (fish display, interactions)

Questline scripting

Bobber machine logic

🛠️ Development Checklist
Phase 1 — Foundation
[ ] Create project structure

[ ] Duplicate Shed TMX and begin interior layout

[ ] Add rooms, wallpaper/flooring regions

[ ] Add stairs + second floor

[ ] Add office area

Phase 2 — Furniture & Tanks
[ ] Create fishtank furniture assets

[ ] Implement tank placement + rotation

[ ] Implement fish‑in‑tank rendering

[ ] Pre‑place tanks in the building

[ ] Add aquarium‑themed decorations

Phase 3 — Catalog System
[ ] Create catalog furniture item

[ ] Build catalog UI

[ ] Populate with tanks + decor

[ ] Add unlock conditions

Phase 4 — Computer Terminal
[ ] Add computer sprite + placement

[ ] Build fish‑tracking UI

[ ] Pull fish data dynamically

[ ] Support modded fish

[ ] Add “where/when to catch” info

Phase 5 — Questline
[ ] Write Willy quest narrative

[ ] Add triggers (Fishing level, fish caught, etc.)

[ ] Add rewards (building unlock, catalog, etc.)

[ ] Add mail + dialogue

Phase 6 — Bobber Machine
[ ] Create machine sprite

[ ] Add crafting/production logic

[ ] Add animations (optional)

Phase 7 — Polish & Release
[ ] Add sound effects

[ ] Add lighting effects for tanks

[ ] Add compatibility notes

[ ] Write NexusMods description

[ ] Publish v1.0

💡 Future Ideas & Stretch Goals
Saltwater tanks with special rules

Breeding tanks for rare fish

Interactive fish behavior (swimming patterns, feeding)

Aquarium visitors (villagers stop by occasionally)

Photo mode inside the aquarium

Seasonal aquarium events

Integration with the big Aquarium mod (optional)

Underwater-themed wallpapers/flooring pack

Animated tank decorations (bubbles, moving plants)

🤝 Contributions
Contributions, suggestions, and pull requests are welcome once the project reaches a stable structure. Feel free to open issues for ideas, bugs, or feature requests.
