# Implementation status

Updated 20 December 2026.

| Item | State |
|---|---|
| Repository and documents | Done |
| Technical study | Done from files and earlier logs, on FM 27.2.1 |
| Proof of concept | Built on branch `study/player-page-poc`, 27 logic tests pass. **Not run in the game** |
| Skin, components, screens | Not started |
| Code in this repository | The commit check and the experiment in `experiments/player-page` |

## Next step
Run the proof of concept in the game, after the owner's yes, and fill in the table in [its notes](../experiments/player-page/README.md). Nothing else is built before that.

## Known gaps in the study
- Layouts were read on an installation changed by another interface mod. Repeat on an unmodified one.
- No new test was run in the game for this study.
- Value shapes behind "Found" names were not checked.
- Nothing was measured yet; the performance numbers are targets.

## Test results
| Date | What | Where | Result |
|---|---|---|---|
| 2026-12-20 | Logic of the player page experiment | .NET, no game | 27 of 27 passed |
| 2026-12-20 | Build against FM 27.2.1's interop assemblies | Mac | No errors, no warnings |
| | In the game | | Not run |
