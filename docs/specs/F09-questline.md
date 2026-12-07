# F09: Willy's questline (unlock)

| Stage | Milestone | Route |
|---|---|---|
| 2 Testable | M7 | Data (+ C# species counter) |

## Player story
Once I'm handy with a rod and friendly with Willy, he writes asking me to visit. At the Fish Shop he tells me about his dream of an aquarium and challenges me to catch ten different fish in two weeks. When I manage it, Robin writes to say she can build me one.

## Flow (decided 2026-12-06)
1. **Trigger** (`Data/TriggerActions`, each morning): fishing level ≥ 2 **and** ≥ 2 hearts with Willy, not yet unlocked. Willy's letter arrives the same morning.
   - *You asked for "Willy's 2-heart event", but vanilla Willy has no 2-heart event (his only friendship event is at 6 hearts, Beach event 711130). We used 2 hearts of friendship instead.*
2. **Letter** "An idea from Willy": come see me at the shop.
3. **Cutscene** in the Fish Shop, after the letter is read, 9am–5pm. Willy talks about his aquarium dream, then adds the special order.
4. **Special order** "Willy's Fish Survey" (a full 14 days; the C# code extends vanilla "TwoWeeks", which ends on next week's Sunday and so gives only 8–14 days): catch **10 different species**. Any collection fish counts, including ones caught before; Seaweed and Algae don't. Checked: every season has 13+ easy-to-medium species in Pelican Town, the Beach, Cindersap Forest and the Mountain lake at fishing level 2, without the Desert, Secret Woods or Ginger Island.
5. **Reward:** the unlock flag `BigDumbYak.HomeAquarium_Unlocked` (silent), 1,000g, and **Robin's letter** the next morning. The aquarium then appears in Robin's menu.
6. **If the order expires** (decided 2026-12-06): **7 days later** Willy sends "Another go at the survey". Reading it starts a fresh 14-day order, and the species count starts over. This repeats every time it expires. The C# code sends the letter, and the letter adds the order itself through `%action AddSpecialOrder`.

## Data (Content Patcher)
`Data/TriggerActions`, `Data/Mail` (2 letters), `Data/Events/FishShop` (`BigDumbYak.HomeAquarium_WillyIntro`, preconditions `n <letter>` and `t 900 1700`), and `Data/SpecialOrders` (`BigDumbYak.HomeAquarium_FishSurvey`). All text, including the cutscene dialogue, is in `i18n/default.json` under `quest.*`, so you can edit it.

## Code (C#)
[Features/FishSurvey.cs](../../src/HomeAquarium/Features/FishSurvey.cs): vanilla objectives count total catches, and custom objective types aren't possible (checked with Mono.Cecil), so the order's Fish objective never matches anything. Instead, the C# code adds 1 for each **new species** caught while the order runs, and stores the list in the player's modData. It also sends the retry letter a week after an expiry. Dev command `ha_quest status | letter | order | fail | retry | reset` (`fail` makes the running survey expire tonight; `retry` sends the retry letter now).

## Open questions
- [x] If the order expires: Willy offers it again by letter a week later (2026-12-06, see Flow 6).
- [x] Multiplayer: species are counted per player, while the order's progress is shared. Fine as is (2026-12-06).

## Test script
Preconditions: in `Mods/Home Aquarium/[CP] Home Aquarium/config.json` set **`UnlockMode` to `Quest`**, then restart. Use a test save. If it already has the aquarium unlocked, run `ha_quest reset` first.

| # | Do | Expect |
|---|---|---|
| 1 | Load and check the console | No red or yellow lines from Home Aquarium |
| 2 | `ha_quest status` | Shows your fishing level, Willy hearts, and everything false/not active. **If it says `Unlocked: True`, run `ha_quest reset`**: an earlier test (e.g. `ha_unlock`) left the flag set, and Robin will show the building. **Then sleep before quitting**, because the reset only saves when the day does. |
| 3 | Check Robin's menu | No Home Aquarium |
| 4 | Fishing ≥ 2 and Willy ≥ 2 hearts (use `debug friendship Willy 600`; exactly 500 drops below 2 hearts overnight), sleep | Next morning: letter from Willy. (Or skip ahead: `ha_quest letter`.) |
| 5 | Read it, go to the Fish Shop between 9am and 5pm | Cutscene plays; dialogue reads well; ends with "Willy added a special order to your journal" |
| 6 | Open the journal's special orders tab | "Willy's Fish Survey", 0/10, 14 days left (whatever the weekday) |
| 7 | Catch a species, then the same species again | Goes 1/10, then stays 1/10 |
| 8 | Catch Seaweed or Green Algae | No change |
| 9 | Catch 10 different species (`ha_caught add (O)<id>` on species you've never caught also counts) | Order completes; collect the reward in the journal: 1,000g |
| 10 | Sleep | Robin's letter arrives |
| 11 | Check Robin's menu | Home Aquarium is listed |
| 12 | Leave the Fish Shop and come back in | The cutscene doesn't replay |
| 12b | `ha_quest reset`, sleep, `ha_quest letter`, read it, enter the Fish Shop and press **Skip** | The special order is still added (14 days); `ha_quest status` shows it active |
| 12c | With the survey running, `ha_quest fail`, sleep | The order is gone or failed; `ha_quest status` shows "expired on day=" today |
| 12d | Sleep 7 days (or `ha_quest retry`) | Letter "Another go at the survey" from Willy |
| 12e | Read it, open the journal | "Willy's Fish Survey" again, 0/10, 14 days. Species caught during the failed run count again |
| 13 | Set `UnlockMode` back to `Always` when done | |

## Stage log
- [x] 1 Spec'd — 2026-12-06 (fishing 2 + 2 Willy hearts; 10 species in 2 weeks; letter → cutscene → order)
- [x] 2 Testable — 2026-12-07 run 5: retry after expiry passes (12c–12e): expired on day 16, letter 7 days later, order back at 0/10 with 14 days. Fixed: the retry check required the cutscene, which `ha_quest order` skips; it now checks whether a survey ever ran. 2026-12-06 run 4: all steps pass, including the skip (12b), 14 days, and Robin's letter. Full run from a new game to the building in Robin's menu went smoothly. Earlier runs: run 1: steps 1–2 OK. Step 3 showed the building because the save still had `Unlocked: True` from earlier testing (expected); run `ha_quest reset` and continue. Run 2: no letter, because the reset was lost when the game quit without saving (`Unlocked: True` again), and `friendship 500` decayed to 1 heart overnight. Not bugs; the script now says to sleep after reset and use 600. Run 3: steps 4–12 pass. Fixed: the order showed 11 days (vanilla TwoWeeks aligns to the week), and it's now a full 14. Robin's letter never reached the mailbox: the game's Mail reward defaults `NoLetter` to **true**, so it was marked received silently. Fixed with `"NoLetter": "false"`. Skipping the cutscene didn't add the order: a skip only runs the event's `setSkipActions` list, so it now adds the order there too (`addSpecialOrder` was moved to just before `end` so it can't run twice).
- [ ] 3 Art-final — (no art; dialogue polish counts as "final")
- [ ] 4 Done —
