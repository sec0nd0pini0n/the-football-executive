# Experiment: the player page

**State on 20 December 2026: run once in FM 27.2.1 on a Mac, then removed again.** A view of ours can live inside FM's player page. One fault found (the name). Version 2 is built and waits for its first run.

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
| Contract page | `PanelManager.Open` with FM's page `PlayerContractCard` and the value `person`. A reading page, not a negotiation | Verified by the owner |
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
| P4 Contract page | **Confirmed by the owner in the game:** the button opened the contract page of the right player. The log alone only showed that FM took the request, 4 times | Owner, log |
| P4 Back | **Confirmed by the owner in the game:** FM went back to the original player page correctly | Owner |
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

## Version 2 (0.0.2): built, NOT run in the game
Build `6d34cb507014`, 20 December 2026. Nothing in this section is proven in FM yet.

| | Cause found | Change |
|---|---|---|
| Name | FM's text is a control character, a coded link, a control character, then the name | FM's own `EmbeddedDataUtilities.RemoveEmbeddedData` takes the link out. Tags and invisible marks go too. Whatever still looks like code becomes "not known" |
| Portrait | FM's layout has three picture boxes, one under the other, each 100 % high: each shrank to a third (260 x 103 in the log) | The boxes lie on top of each other, each as large as the frame. FM still chooses the picture. Frame 260 x 310, smaller in a low window, always the same shape |
| "no background" in the log | FM keeps the picture in `sprite` or `image` | The log reads those, with the size of the picture and of its box |
| No picture | | After 5 s: "Portrait: FM shows none" |
| Contract page | `Open` returns nothing | The plugin looks for the page among FM's open pages for 10 s and compares its player with ours. It writes "NOT seen: not confirmed" when it did not see it, and notes the way back |
| Giving FM's page back | 11 of 11 in Version 1 | Same order as before. Every part is read again after it was given back; one that failed is tried again up to 10 times, and no new view is offered meanwhile. The view also leaves when FM rebuilds its page, and after any error |
| Memory | The click callbacks of every view were kept for the session | They are let go with the view; the switch is made once. Two small values per view stay on purpose, because FM may still hold them |

### Finding the 496 ms hitch
The cause is **not known yet**. In Version 1 it fell in the 18,000 frames in which a career was loaded and the first player page was opened. Two steps ran there for the first time inside the measured part, and are suspects, not findings: opening a font of the computer, and looking through FM's whole scene for its busy flag. Neither was changed, so that Version 2 can show which it is.

Measured by name: looking for the page, the switch, building the view, hiding and giving back, asking for values, every answer of FM, the portrait layout, looking for the picture, the contract page, every click, the font, the scene search.
- A line `[slow]` only when one of our frames or an answer takes 16 ms or more: each step with its own time, the time outside the steps, and memory clean-ups of the mods' side. At most 30 lines in a session.
- One line with count, average and worst per step each time the view closes.
- The slowest of FM's next 5 frames after showing and after giving back: FM draws our view after our code has ended.

### Checked without the game
- 71 logic tests pass (27 in Version 1). The new ones were seen to fail first.
- Names with accents, apostrophes, Cyrillic, Chinese, Korean and Arabic letters. A stand-in takes the place of FM's own function, which runs only in the game.
- A browser model with FM's layout rules gives 260 x 103 for Version 1, the number in FM's log, and the full frame for Version 2. Pictures of 260x310, 250x250, 200x400 and 400x200 fit whole.
- Two clean builds gave the same file, without warnings.
- The finished file has no Harmony hook, no file or internet access and no edit session. It asks FM for two properties: `Name` and `ClubAppearancesThisSeason`.

### Open
- Everything in FM itself, first of all the name and the portrait.
- If FM fills two of the three boxes at once, they would cover each other. The log would show it.
- A day passing while the view is open was not tried. The view leaves when FM is working, checked 10 times a second.
- Windows: not tested.

## Known limits
- The whole page is replaced while the view is open, its header included.
- Between FM closing the page and our giving it back there can be one frame. FM reuses its pages, so this must be watched.
- Whether FM's own background work for hidden parts goes on is unknown.
- If another interface mod changes the same page, the result may differ. Test first as the game is, then without that mod.
- The text font is the computer's Arial; Chinese and Korean names may lack letters.
