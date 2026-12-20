# Implementation status

Updated 20 December 2026.

| Item | State |
|---|---|
| Repository and documents | Done |
| Technical study | Done from files and earlier logs, on FM 27.2.1 |
| Proof of concept | Run once in the game on a Mac. The main idea works; a second short run is needed. [Results](../experiments/player-page/README.md) |
| Navigation, themes, Launcher, Update Centre | Designed on paper, with mockups. Not built, not tested |
| Skin, components, screens | Not started |
| Code in this repository | The commit check and the experiment in `experiments/player-page` |

## Next step
After the owner's yes: correct the name, name the long frames, draw the face large, and run a second short test. Then Windows. The full player profile is not started before that.

## Known gaps in the study
- Layouts were read on an installation changed by another interface mod. Repeat on an unmodified one.
- One run in the game, on one Mac. Nothing of this project has run on Windows.
- Value shapes behind "Found" names were not checked.
- One 496 ms hitch is not explained.

## Test results
| Date | What | Where | Result |
|---|---|---|---|
| 2026-12-20 | Logic of the player page experiment | .NET, no game | 27 of 27 passed |
| 2026-12-20 | Build against FM 27.2.1's interop assemblies | Mac | No errors, no warnings |
| 2026-12-20 | Player page experiment in FM 27.2.1 | Mac, standard skin | No crash or error; view, face and number work; name shown as code; one 496 ms hitch |
