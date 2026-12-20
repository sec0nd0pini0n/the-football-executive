# System architecture

Based on [TECHNICAL_RECONNAISSANCE.md](TECHNICAL_RECONNAISSANCE.md). Points marked (P1) to (P4) depend on the proof of concept.

## Decision: two parts that work together
1. **Skin**: a normal FM skin folder. Colours, type, borders and spacing for the whole game. Works without the plugin.
2. **Plugin**: a BepInEx plugin that builds new layouts for chosen screens. Every screen falls back to FM's own page if anything fails.

| Approach | Verdict |
|---|---|
| Skin only | Safe, but no new layouts |
| Plugin only | New layouts, but every other screen would look foreign |
| **Skin and plugin** | **Chosen** |
| Replacing the game's bundles | Rejected: changes game files, breaks at every update, and would mean sharing the game's property |
| Harmony hooks on the UI | Rejected: crashed FM before |

## How one screen works
1. `ScreenWatcher` notices that a known FM page opened. Looks after a click or key press, not on every frame.
2. The page's subject (player, club, team) is taken from the page itself. (P1)
3. FM's content is hidden, not removed, and our view is added in the same page. Header, navigation and back button stay FM's. (P2)
4. `Services` read the values, a few per frame, and fill the view as they arrive.
5. Portraits are FM's own `PersonPicture`, given a person. (P3)
6. Actions open FM's own page or dialog. (P4)
7. When the page closes, everything is released. If any step throws, our view is taken away and FM's content shown again.

## Parts
| Part | Job | Touches the game? |
|---|---|---|
| `Core` | Screen state, formatting, text, layout maths, colour maths | No, fully tested |
| `GameIntegration` | Requests, safe release, page recognition, page opening | Yes, the only place |
| `Services` | Player, Club, Squad data as plain records | Through GameIntegration |
| `Components` | Portrait, attribute row, stat, table, tabs, section head | UI Toolkit only |
| `Screens` | Dossier, ExecutiveReport, Roster | Components and Services |
| `Performance` | Frame budget, timings, idle check | No |

Rule of direction: Screens use Components and Services; Services use GameIntegration; nothing points back.

## Rules for game access
- Never ask properties of edit-session objects.
- Release requests only after FM's queue can no longer reach them.
- No Harmony hooks on the UI.
- A value not received is shown as "not known", never guessed.
- Amounts and wages follow the player's FM settings.

## Folders
Created when their first real file exists: `src/TheFootballExecutive/<part>`, `src/Tests`, `skin/`, `assets/`. `data/` is folded into `Core`, because it would hold only records.

## Performance budget (targets, not measured yet)
Nothing on screen: under 0.05 ms per frame. Reading: at most 1 ms per frame. Building a screen: spread over frames, at most 4 ms each. Extra memory: under 60 MB. No animation without a user's action.
