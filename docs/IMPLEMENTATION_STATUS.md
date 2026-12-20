# Implementation status

Updated 20 December 2026.

| Item | State |
|---|---|
| Repository and documents | Done |
| Technical study | Done from files and earlier logs, on FM 27.2.1 |
| Proof of concept | Three versions run in the game on a Mac. View, name, portrait, shirt number, position, appearances, quick changes of player, contract page and way back work. The half-second frame is gone. [Results](../experiments/player-page/README.md) |
| Skin, components, screens | Not started |
| Code in this repository | The commit check and the experiment in `experiments/player-page` |

## Next step
The owner decides on the results of Version 3. Open: Windows, a player who really has no picture, the short flash of FM's page between players. The full player profile is not started before that.

## Known gaps in the study
- Layouts were read on an installation changed by another interface mod. Repeat on an unmodified one.
- Three versions in the game, on one Mac. Nothing of this project has run on Windows.
- Value shapes behind "Found" names were not checked.
- FM sometimes gives no shirt number for a player who had one before. Cause not known.

## Test results
| Date | What | Where | Result |
|---|---|---|---|
| 2026-12-20 | Logic of the player page experiment | .NET, no game | 27 of 27 passed |
| 2026-12-20 | Build against FM 27.2.1's interop assemblies | Mac | No errors, no warnings |
| 2026-12-20 | Player page experiment in FM 27.2.1 | Mac, standard skin | No crash or error; view, face and number work; name shown as code; one 496 ms hitch |
| 2026-12-20 | Player page experiment, version 2, in FM 27.2.1 | Mac, standard skin | No crash or error; name, portrait and number right; page given back 4 of 4; one 473 ms frame, 461 of it a font |
| 2026-12-20 | Logic of the player page experiment, version 3 | .NET, no game | 93 of 93 passed |
| 2026-12-20 | Player page experiment, version 3, in FM 27.2.1 | Mac, standard skin | No crash or error; 43 views, page given back 43 of 43; 24 quick changes right; no frame of ours over 16 ms when the first player page opens |
