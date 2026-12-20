# Experiment: the player page

**State on 20 December 2026: three versions run in FM 27.2.1 on a Mac, then removed again.** A view of ours can live inside FM's player page and follow from player to player. The long frame of versions 1 and 2 is gone in Version 3. Windows is not tested.

The smallest test of the idea in `docs/DEVELOPMENT_ROADMAP.md`. It is not the design and not the final structure.

## What it does
1. When FM's player page is open, a small "Test view" button appears in its bottom right corner. Nothing else changes by itself.
2. A click hides FM's content on that page and shows: the player's name, shirt number, position, club appearances this season, FM's own portrait, "Open FM's contract page", "Back to FM's page", and a button that takes the portrait away for a test.
3. The view follows to the next player. FM's page comes back by itself when the page closes, FM processes days, or the test makes three errors.

A value that does not arrive is shown as "not known". There is no made-up data.

## How
| Part | Way | Grade |
|---|---|---|
| Find the page | `PanelManager.GetAllOpenPanels`, page named `PlayerReport` | Verified |
| Whose page | The value `player` that FM gave the page; used only if it is a plain `PersonReference` | Verified |
| Name, numbers, position | `BindingUtils.Request` for `Name`, `SquadNumber`, `PositionCombinedString` and `ClubAppearancesThisSeason` | Verified; the name needs unwrapping |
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

## Version 3 (0.0.3)
Build `11609b5eaf49`, 48,640 bytes, 20 December 2026. The build that was tested is the one described here.

### Result in the game
FM 27.2.1 on a Mac, standard skin, one session of about 8 minutes, one other plugin on (the owner's Second Opinion 0.7.35). The view was shown 43 times, for 26 players. FM was closed without saving and the build was removed.

| Question | Result |
|---|---|
| Goalkeeper (Gianluigi Donnarumma) | Name, portrait, GK, shirt number 1 and 42 appearances, all as on FM's page |
| Other players | 7 players compared with FM's own page, Donnarumma included: shirt number and position the same for all 7, appearances for the 6 where they were compared |
| Quick changes | 24 clicks without a pause, 12 down and 12 up: each player shown with their own values and picture. Never more than one view on a page |
| FM's page given back | 43 of 43, every part read again |
| No portrait | **Simulated** with a test button: a quiet "No portrait" in the empty frame. The next player had their picture, and so had the first one when opened again |
| Generated face | Drawn whole, 128 x 128 enlarged to 260 x 260 |
| Contract page and back | Right player, seen open after 0.3 s, and back |
| Second Opinion | Its window opens over our view and follows the player. Text was typed in one of its fields: it arrived, and FM did not react. Its settings file is unchanged |
| Left open by the test | 4 clicks and 4 questions to FM after every check from view 3 to view 43. They wait for FM's queue to pass them; the number does not grow |
| Crash, error | None |
| Other files | Game, skin and saves unchanged |

### Time, compared with Version 2
One session each, on the same Mac. Not an average of many runs.

| | Version 2 | Version 3 |
|---|---|---|
| Opening the first player page | 473 ms frame, 461 of it a font | No frame of ours over 16 ms |
| Font | Opens the computer's Arial | Takes over FM's own (`NotInter-Regular`), already in memory |
| Showing the view, first time | 23.2 ms | 24.9 ms |
| Showing the view, later | 5.3 ms or more | 0.7 ms on average, 3.8 at most |
| From one player to the next | Not possible: the view closed | 0.6 ms on average, 2.2 at most |
| FM's slowest of the 5 frames after showing | 50 to 100 ms | 33 or 34 ms in 40 of 43; 66, 67 and 79 ms in the others |
| FM's slowest of the 5 frames after giving back | 33 to 114 ms | 33 to 97 ms |
| FM's memory, samples 5 s apart | At most 1.7 GB | At most 1.6 GB |

The picture arrives 0.11 to 0.17 s after the rest.

### The first build was rejected
Build `0f07afc53d0e` looked for a font among the parts of FM's page. It looked at 800 parts for every player, found none, and took up to 32 ms each time. The search was removed: a text without a font of its own takes over the page's font. All results above are from the second build.

### What changed
- The view stays on from player to player until it is closed.
- Shirt number and position. The number of Version 2 was the club appearances, not the shirt number; both are shown now.
- A notice when no picture came after 1.5 s. A picture that comes later takes its place.
- The log has one line per view with the time of each value, counts what was made and let go, and tells first from later openings.

### Faults and limits found
1. **FM's own page shows for a moment** between two players, before our view covers it. Caught on one picture. How long it lasts was not measured.
2. **FM sometimes gives no shirt number** for a player who had one earlier in the session. FM's own page showed none either at that moment for the one player compared. The cause is not known; our view says "not known".
3. The first showing, 24.9 ms, is in the log but not as a `[slow]` line, because it runs inside the click.
4. Second Opinion lost the open player after about 50 quick changes, on FM's own page too. It reads a short list of events that FM keeps, and the oldest had dropped out. Visiting another page of FM cured it. Our view does not cause it.

### Checked without the game
- 93 logic tests pass. The new ones were seen to fail first.
- Two clean builds gave the same file, without warnings.
- The finished file has no Harmony hook, no internet access and no edit session.

### Not tested
A player for whom FM really has no picture, a licensed picture without a facepack, a long session, a day passing while the view is open, other resolutions, Chinese and Korean names, Windows.

## Version 2 (0.0.2)
Build `6d34cb507014`, 20 December 2026.

### Result in the game
20 December 2026, FM 27.2.1 on a Mac, standard skin, one session of about 10 minutes. The view was shown 4 times, for 3 players. The build was removed afterwards.

| Question | Result |
|---|---|
| Name | **Right** for all 3, without code, an accent included |
| Portrait | **Large and whole.** Facepack pictures (260 x 310) are drawn at 218 x 260, a computer-generated one (128 x 128) at 260 x 260, so it looks a little soft. The inner box is 260 x 260, not the 260 x 310 of the frame |
| Number | **Same as FM's page** for the player compared: 41, which FM writes as 40 (1) |
| FM's page given back | 4 of 4, every part read again |
| Contract page and back | Right player, seen open after 0.3 s; the way back was seen too |
| Crash, error | None |
| Memory | FM at most 1.7 GB in samples 5 s apart. One session doesn't show whether memory grows |
| Other files | Game, skin and saves unchanged |

**The long frame, found.** Opening a font of the computer took 461 ms of a 473 ms frame, once, when the first player page opened. It is the likely cause of the 496 ms in Version 1, which did not name its steps. The next build must not load a font that way.

Also over 16 ms:
- Looking for a player page: 34.2 ms and 16.1 ms, once each (0.2 ms on average).
- 39.2 ms outside the named steps, together with a memory clean-up.
- FM's own slowest frame just after showing our view: 50 to 100 ms; after giving back: 33 to 114 ms. There is no measurement without our view to compare with.

**Not tested:** a goalkeeper in our view, a licensed picture without a facepack, a player without any picture, quick changes between many players, Windows.

### What changed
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
Written before the run; the result is above. In Version 1 it fell in the 18,000 frames in which a career was loaded and the first player page was opened. Two steps ran there for the first time inside the measured part, and are suspects, not findings: opening a font of the computer, and looking through FM's whole scene for its busy flag. Neither was changed, so that Version 2 can show which it is.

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
- The font: corrected in Version 3.
- If FM fills two of the three boxes at once, they would cover each other. The log would show it.
- A day passing while the view is open was not tried. The view leaves when FM is working, checked 10 times a second.
- Windows: not tested.

## Known limits
- The whole page is replaced while the view is open, its header included.
- Between FM closing the page and our giving it back there can be one frame. FM reuses its pages, so this must be watched.
- Whether FM's own background work for hidden parts goes on is unknown.
- If another interface mod changes the same page, the result may differ. Test first as the game is, then without that mod.
- The text font is the one of FM's page. Names in Chinese and Korean were not tried.
