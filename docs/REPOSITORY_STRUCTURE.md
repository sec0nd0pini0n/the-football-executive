# Folders and stages of code

| Folder | Holds | Today |
|---|---|---|
| `experiments/` | Test code that answers one question, each with its notes, logic and tests | Player page |
| `src/` | Stable development code: the BepInEx plugin, its interface components, its tests | Empty |
| `skin/` | The FM skin: style sheet, fonts with a licence | Empty |
| `assets/` | Original graphics and branding | README banner |
| `docs/` | All documents | |
| `tools/` | Check for files that must not be public; the program that draws the mockups | |
| `.github/` | Forms, pull request text, dependency updates, automatic checks | |

Inside `src/` the parts are those of the [architecture](SYSTEM_ARCHITECTURE.md): `Core`, `GameIntegration`, `Services`, `Components`, `Screens`, `Performance`, and `Tests`. A folder is made when its first real file exists.

## Three stages
| Stage | Where | Needed to get there |
|---|---|---|
| **Experimental** | `experiments/`, branches `study/…` | A question and a way to undo it |
| **Stable development** | `src/` and `skin/` on `main` | Passed in the game on the owner's computer, automatic tests pass, pull request |
| **Ready for release** | A version tag on `main` | Everything in [RELEASES.md](RELEASES.md) |

Code moves up only by a pull request. Experimental code is never packed for download.

## Branches
- `main`: always builds. Changes arrive by pull request. Never force-pushed or deleted.
- `study/…`, `feature/…`, `fix/…`, `docs/…`, `chore/…`: work in progress. Finished steps are pushed there directly.
