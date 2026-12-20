# Roadmap

Five phases. Each ends with a check in the game, not with a date. Nothing here is released yet.

**Labels:** *In development* is being worked on now. *Planned* is decided. *Research* means we don't know yet whether FM allows it. *Long-term vision* is where we want to go. *Released* can be downloaded.

## Phase 1: Foundation
| | Label |
|---|---|
| Technical study of FM 27 | Done, nothing to download |
| Own view inside FM's player page | In development. Works on a Mac in experiments, Windows not tested |
| [Design system](docs/DESIGN_SYSTEM.md) with three themes | In development, on paper |
| [Screen-first layout](docs/SCREEN_FIRST_DESIGN.md), 13-inch laptop first | In development, on paper |
| Fonts with an open licence | Planned |

**Finished when** the base (a way in, a way back, theme, text sizes) works on a Mac and on Windows.

## Phase 2: Executive experience
| | Label |
|---|---|
| Player Dossier | Planned |
| Choosing a theme | Planned |
| [Global navigation](docs/GLOBAL_NAVIGATION.md) | Research. A prototype decides |
| [Executive Launcher](docs/EXECUTIVE_LAUNCHER.md) | Research |
| [Update Centre](docs/UPDATE_CENTRE.md) | Planned |
| Executive Report (club page) | Planned |

**Finished when** every FM page can still be reached, and FM's own pages come back if anything fails.

## Phase 3: Recruitment and transfers
| | Label |
|---|---|
| First-Team Roster | Planned |
| Recruitment Centre, shortlist, transfer pages | Research |
| [Second Opinion × TFE](docs/SECOND_OPINION.md), a separate premium integration | Planned. First experiment with made-up data done |

## Phase 4: Football intelligence
| | Label |
|---|---|
| Training, development, staff, registration | Research |
| Tactics and match preparation | Research |
| Second Opinion's advice beside contracts, transfers and loans (premium) | Research |

## Phase 5: The complete executive interface
| | Label |
|---|---|
| The same language on every screen of the game | Long-term vision |
| Finished stable version | Long-term vision |

Speed, screen sizes, facepacks and new FM versions are checked in every phase, not at the end.

## Where the earlier eight phases went
The [milestones](https://github.com/sec0nd0pini0n/the-football-executive/milestones) and issues keep their old numbers until the owner changes them.

| Earlier phase | Now |
|---|---|
| 1 Proof of concept | 1 |
| 2 Player Dossier, 4 Club Executive Report | 2 |
| 3 Squad management | 3 |
| 6 Competition, recruitment and tactics | 3 and 4 |
| 5 Global redesign, 8 Public release | 5 |
| 7 Performance and compatibility | All |

## Smallest proof of concept
On the **player page only**, a plain panel with no design that shows: the player's real name, **FM's own portrait widget with the DF11 face**, one real number, and a button back to FM's view.

| Question | Passed when |
|---|---|
| P1 Whose page is it? | Name is right for five players, also of other clubs |
| P2 Can our view live in FM's page? | FM's content is hidden and comes back; back button and navigation work |
| P3 Does FM's portrait work in our layout? | DF11 face, licensed face, generated face and a missing face look as in FM |
| P4 Can we open FM's pages? | The button opens FM's contract page for the same player |

Also measured: time per frame, memory, 50 pages opened and closed without a crash.

**If P3 fails:** leave FM's portrait where it is and build around it. **If P2 fails:** skin only, plus a separate window for the dossier; the goals must then be discussed again.

## Open decisions
1. Installer or folders to copy by hand.
2. Final licence.
3. Fonts.
