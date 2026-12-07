# Testing

## One-time setup
1. Finish [ROADMAP M0](ROADMAP.md#m0--foundation-mostly-done) steps 1–3, so that `dotnet build` deploys to `Mods/Home Aquarium/`.
2. Make a test save called **AquaTest**. Keep it away from your real farm.
3. Give it room and money. In the SMAPI console, after loading the save: `debug money 1000000`. The game's own debug commands are typed after `debug`.
4. Back up the save folder (`%appdata%\StardewValley\Saves\AquaTest_...`) as `AquaTest_clean`. Copy it back whenever a test needs a fresh start. This matters most for the questline (F09).

## The loop
| You changed… | Do this |
|---|---|
| `content.json`, i18n, a `.tmx`, a `.png` | `dotnet build`, then in the SMAPI console `patch reload BigDumbYak.HomeAquarium.CP`. If you're inside the building, leave and re-enter to see map changes. |
| C# code | `dotnet build`, then restart the game. |

## Console commands

### Ours (C# mod)
| Command | What it does |
|---|---|
| `ha_status` | Unlock flag, number of aquariums on the farm, species caught, fishing level |
| `ha_unlock` / `ha_relock` | Add or remove the mail flag that unlocks the building at Robin's |
| `ha_build <x> <y>` | Instantly builds an aquarium on the Farm with its top-left tile at x,y. Skips Robin. |
| `ha_tanks` | Gives one of each Home Aquarium tank. |
| `ha_mail <check\|remove> <id>` | Shows or removes a letter / mail flag for the current player (vanilla has no remove command). |
| `ha_tracker` | Opens the fish-tracking computer menu without needing the computer. |
| `ha_give <itemId> [count]` | Gives any item by ID, e.g. `ha_give (O)BigDumbYak.HATest_Guppy 3`. |
| `ha_trophies` | Shows fish-species progress and the four trophy thresholds. |
| `ha_caught add\|remove <fishId>` / `ha_caught fill <n>` | **Test saves only.** Marks fish as caught or uncaught, or fills your collection up to n species. |
| `ha_quest status\|letter\|order\|fail\|retry\|reset` | Willy's questline: show state, put the letter in your mailbox, add the special order directly, make the running survey expire tonight, send the "try again" letter now, or reset everything (including the unlock flag). **Sleep after `reset`**, or quitting undoes it. |
| `ha_catalogue` | Gives an Aquarium Catalogue (normally mailed when an aquarium is built). |
| `ha_gsq <query>` | Evaluates any game state query, e.g. `ha_gsq PLAYER_HAS_MAIL Current BigDumbYak.HomeAquarium_Unlocked Any`. Use it to test quest conditions before wiring them. |

### Content Patcher
| Command | What it does |
|---|---|
| `patch summary BigDumbYak.HomeAquarium.CP` | Shows which patches applied, and why any didn't |
| `patch reload BigDumbYak.HomeAquarium.CP` | Reloads JSON, maps and images live |
| `patch export Data/Buildings` | Writes the final merged data to a file, to check what the game actually sees |

### Dev switches (`Mods/Home Aquarium/[CP] Home Aquarium/config.json`)
| Setting | Dev | Release |
|---|---|---|
| `UnlockMode` | `Always` (building always in Robin's menu) | `Quest` |
| `InstantBuild` | `true` (Robin builds overnight in 0 days) | `false` |

## The gate: a clean log
After every test, open `%appdata%\StardewValley\ErrorLogs\SMAPI-latest.txt` and search for `Home Aquarium`. **No `ERROR` or `WARN` lines from our two mods** is part of every stage gate.

To ask Claude for help, paste the relevant lines, or paste the whole file's path. Uploading to smapi.io/log is optional and shares the log publicly by link, so it's your call.

## Test scripts
Each spec in [specs/](specs/) ends with a numbered **Test script**. Run its steps in order and note any step that doesn't match its expected result. A stage is only passed when every step matches.

## Multiplayer (Stage 4 "Done" only)
Host on one PC and join from a second instance or a friend's PC. Check: the farmhand can enter, the stairs work for both players, furniture moved by one player shows for the other, and the menus work for the farmhand.

## Test fish pack (dev only)
`tools/test-packs/[CP] HA Test Fish` imitates a fish mod, so we don't need a real one with its dependencies. To install it, copy the folder into `Mods/`; to remove it, delete it there. It's never part of the release.
- **Test Guppy** `(O)BigDumbYak.HATest_Guppy`: has full `Data/Fish` data and spawns in the Pelican Town river (50% of casts), but **no** `Data/AquariumFish` entry. Use it to test the tank fallback and the tracker.
- **Test Mystery Fish** `(O)BigDumbYak.HATest_Mystery`: a fish item with no `Data/Fish` entry. The tracker should show "Its mod doesn't include fishing data".
