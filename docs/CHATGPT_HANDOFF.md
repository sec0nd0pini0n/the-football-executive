# Handoff for ChatGPT: The Football Executive

Updated 20 December 2026. Repository: **public**.

## Current status
Early development, nothing to download. `main` is at `eb61aca`. This file is on branch `docs/product-direction`, which follows `1838e14` (pull request 30).

## Completed
- `1838e14` product direction: navigation, three themes, Launcher, Update Centre
- `2cbcfc9` mockups of the collaboration with Second Opinion; the core is free
- `dcee2d9` Second Opinion stays its own product
- `d196eca` design of the update notices
- Player page experiment, versions 2 and 3, on `study/player-page-poc` (`912acbd`, draft pull request 19)

## Files created or changed
- `docs/`: GLOBAL_NAVIGATION, EXECUTIVE_LAUNCHER, DESIGN_SYSTEM, IMPLEMENTATION_STATUS and others
- `experiments/player-page/`

## Decisions
- The core of the interface is free
- Design first for a 13-inch MacBook Air M2
- No game files or facepack pictures in the repository
- Concept pictures are never presented as working screens

## Bugs and errors
- The name was shown as code on the first experiment
- One pause of 496 ms in the game is not explained

## Tests
| What | Result |
|---|---|
| Logic of the player page experiment | 27 of 27 passed, 20 December 2026 |
| Build against FM 27.2.1 | No errors, no warnings |
| First run in FM 27.2.1 on a Mac | No crash; the name was shown as code; one pause of 496 ms |

These results are for the first version, as recorded in `docs/IMPLEMENTATION_STATUS.md`. Nothing of this project has run on Windows.

## Outstanding
- Decide on pull requests 30, 20 and 19
- Second short run in the game
- Test on Windows

## Blockers
- Implementation needs the owner's approval

## Recommended next steps
- Review the navigation and theme documents for contradictions
- Comment on the order of work before any screen is built

## Read more
- `docs/IMPLEMENTATION_STATUS.md`, `docs/GLOBAL_NAVIGATION.md`, `ROADMAP.md`

## Rules for this file
- Written by Claude Code after a significant session, for a reader with read access only (ChatGPT through GitHub).
- Never holds keys, passwords, tokens, `.env` contents, access codes, email addresses, real names or home folders.
- It is a summary. The code, the commits and the linked documents decide when they differ.
- It is never pushed automatically.
