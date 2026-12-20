# Experiment: the player page

**State on 20 December 2026: built, not run in the game.** Nothing has been installed. Every question below is still open until it has been seen in FM 27.

The smallest test of the idea in `docs/DEVELOPMENT_ROADMAP.md`. It is not the design and not the final structure.

## What it does
1. When FM's player page is open, a small "Test view" button appears in its bottom right corner. Nothing else changes by itself.
2. A click hides FM's content on that page and shows: the player's name, FM's own portrait, his club appearances this season, "Open FM's contract page", "Back to FM's page".
3. FM's page comes back by itself when the player changes, the page closes, FM processes days, or the test makes three errors.

A value that does not arrive is shown as "not known". There is no made-up data.

## How
| Part | Way | Grade |
|---|---|---|
| Find the page | `PanelManager.GetAllOpenPanels`, page named `PlayerReport` | Experiment |
| Whose page | The value `player` that FM gave the page; used only if it is a plain `PersonReference` | Experiment |
| Name, number | `BindingUtils.Request` for `Name` and `ClubAppearancesThisSeason` | Both values were read before by an earlier plugin: Verified. From this page: Experiment |
| Face | FM's own `PersonPicture` layout, given the player through FM's `BindingRoot`. No facepack folder is read | Experiment |
| Contract page | `PanelManager.Open` with FM's page `PlayerContractCard` and the value `person`. A reading page, not a negotiation | Experiment; page number Found in FM's catalogue |
| Hide and give back | Inline `display` of the page's parts, each restored to its own earlier value | Logic tested; in the game: Experiment |

No Harmony hooks, no game file, no write to the career, no internet, no file written. Log lines go to BepInEx's normal log.

## Build and test
```sh
cd tests && dotnet test
cd ../plugin && dotnet build -c Release -o <any folder> -p:FM27BepInEx="<BepInEx folder of a mod-ready FM27>"
```
The build never copies anything into the game.

## Questions for the first run
| | Passed when | Result |
|---|---|---|
| P1 | The name is right for five players, also of other clubs | Not run |
| P2 | FM's page hides and comes back whole; back and menu work; 50 switches without trouble | Not run |
| P3 | DF11, licensed, generated and missing faces look as on FM's page | Not run |
| P4 | FM's contract page opens for the same player, and FM's back button returns | Not run |
| Number | Equals FM's own figure | Not run |
| Time | Average under 0.05 ms per frame with nothing shown | Not run |

The log marks its lines `[P1]` to `[P4]`, `[number]` and `[time]`. For `[P3]` it also gives the size of the picture FM put there; faces of the DF11 pack studied here are 260 x 310.

## Known limits
- The whole page is replaced while the view is open, its header included.
- Between FM closing the page and our giving it back there can be one frame. FM reuses its pages, so this must be watched.
- Whether FM's own background work for hidden parts goes on is unknown.
- If another interface mod changes the same page, the result may differ. Test first as the game is, then without that mod.
- The text font is the computer's Arial; Chinese and Korean names may lack letters.
