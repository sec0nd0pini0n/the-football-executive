# Experiment: the player page

**State on 20 December 2026: run once in FM 27.2.1 on a Mac, then removed again.** A view of ours can live inside FM's player page. One fault found (the name), two points still open.

The smallest test of the idea in `docs/DEVELOPMENT_ROADMAP.md`. It is not the design and not the final structure.

## What it does
1. When FM's player page is open, a small "Test view" button appears in its bottom right corner. Nothing else changes by itself.
2. A click hides FM's content on that page and shows: the player's name, FM's own portrait, the club appearances this season, "Open FM's contract page", "Back to FM's page".
3. FM's page comes back by itself when the player changes, the page closes, FM processes days, or the test makes three errors.

A value that does not arrive is shown as "not known". There is no made-up data.

## How
| Part | Way | Grade |
|---|---|---|
| Find the page | `PanelManager.GetAllOpenPanels`, page named `PlayerReport` | Verified |
| Whose page | The value `player` that FM gave the page; used only if it is a plain `PersonReference` | Verified |
| Name, number | `BindingUtils.Request` for `Name` and `ClubAppearancesThisSeason` | Verified; the name needs unwrapping |
| Face | FM's own `PersonPicture` layout, given the player through FM's `BindingRoot`. No facepack folder is read | Verified |
| Contract page | `PanelManager.Open` with FM's page `PlayerContractCard` and the value `person`. A reading page, not a negotiation | Experiment; page number Found in FM's catalogue |
| Hide and give back | Inline `display` of the page's parts, each restored to its own earlier value | Verified |

No Harmony hooks, no game file, no write to the career, no internet, no file written. Log lines go to BepInEx's normal log.

## Build and test
```sh
cd tests && dotnet test
cd ../plugin && dotnet build -c Release -o <any folder> -p:FM27BepInEx="<BepInEx folder of a mod-ready FM27>"
```
The build never copies anything into the game.

## First run, 20 December 2026
**Setup:** FM 27.2.1 (Steam), macOS 27.3 on an Apple M2 with 8 GB, BepInEx 6.0.0-be.788, FM's standard skin, build `e3d57c4e87df`. One other plugin was on, the owner's Second Opinion 0.7.35; no other interface mod. All 13 page files that a skin had changed earlier matched Steam's fingerprints again. About 7 minutes, 11 views opened, career not saved.

Seen: **log** = written by the plugin; **picture** = on a screenshot; **owner** = to be confirmed by the person who tested.

| | Result | Seen |
|---|---|---|
| P1 Whose page | The right player on the one page in the screenshot. **Fault:** the name is shown as code, because FM sends `Name` wrapped in a link ("Click to view ...") and the test did not unwrap it | Picture |
| P2 Our view in FM's page | Shown 11 times, FM's content given back 11 times without an error: 3 by our button, 4 by itself when FM closed the page, 4 before opening the contract page. FM's menu and player tabs stayed visible above it | Log, picture |
| P2 FM's page looks whole again | Not reported yet | Owner |
| P3 Facepack | The face is the same picture as in the installed DF11 pack, chosen by FM itself | Picture compared with the pack |
| P3 Size | FM's layout draws it small, about 92 x 113 in a space of 260 x 310. The layout decides, not the space | Picture |
| P3 Generated and missing faces | Not reported yet | Owner |
| P4 Contract page | FM was asked 4 times without an error, and a player page was opened again after three of them. That the page appeared for the same player is not reported yet | Log, owner |
| Number | Club appearances arrived every time; 41 in the screenshot. Comparison with FM's figure not reported yet | Log, picture, owner |
| Second Opinion | Started complete, its window was opened on the same run, no error in its log, its files unchanged | Log |
| Stability | No crash, no error, no crash report | Log |

### Time
| | |
|---|---|
| Before a career was loaded | 0.001 ms per frame on average |
| Later 18,000 frames, career loaded | about 0.05 ms per frame on average, nearly all of it in a few long frames |
| Worst frame | **496 ms, one visible hitch. Cause not known**; the test did not note which step it was |
| Showing the view | 2 to 6 ms, twice 21 to 25 ms |
| FM as a whole | processor 49 % on average (100 % is one core), at most 1.4 GB memory. No run without the plugin to compare with |

The time inside clicks is counted under "Showing the view", not per frame.

### Faults in the test itself
1. The name must be unwrapped, and anything still in code must become "not known". The check let it through.
2. The log looked for the face only as a background picture and said "no background" although it was there. FM draws it another way.
3. The line "Face: loading" was not changed until 3 seconds after the face appeared.
4. Long frames are measured but not named.

The screenshot is not in this repository: it shows a facepack picture and a club crest.

## Known limits
- The whole page is replaced while the view is open, its header included.
- Between FM closing the page and our giving it back there can be one frame. FM reuses its pages, so this must be watched.
- Whether FM's own background work for hidden parts goes on is unknown.
- If another interface mod changes the same page, the result may differ. Test first as the game is, then without that mod.
- The text font is the computer's Arial; Chinese and Korean names may lack letters.
