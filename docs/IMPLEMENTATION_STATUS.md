# Implementation status

Updated 20 December 2026.

| Item | State |
|---|---|
| Repository and documents | Done |
| Technical study | Done from files and earlier logs, on FM 27.2.1 |
| Proof of concept | Run once in the game on a Mac. The main idea works; the contract page and the way back are confirmed by the owner. Version 2 (name, portrait, measuring) is built and not run in the game yet. [Results](../experiments/player-page/README.md) |
| Skin, components, screens | Not started |
| Code in this repository | The commit check and the experiment in `experiments/player-page` |

## Next step
After the owner's yes: run Version 2 in the game. Then Windows. The full player profile is not started before that.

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
