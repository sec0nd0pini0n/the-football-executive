<p align="center"><img src="assets/branding/banner.svg" alt="The Football Executive: a new standard for Football Manager interfaces" width="100%"></p>

<p align="center">
  <img alt="Status: early development" src="https://img.shields.io/badge/status-early%20development-B49A65?labelColor=202820">
  <img alt="Download: none yet" src="https://img.shields.io/badge/download-none%20yet-C87970?labelColor=202820">
  <a href="docs/COMPATIBILITY_REPORT.md"><img alt="Tested on FM 27.2.1 for Mac, experiment only" src="https://img.shields.io/badge/experiment%20run%20on-FM%2027.2.1%20(Mac)-29382E?labelColor=202820"></a>
  <a href="https://github.com/sec0nd0pini0n/the-football-executive/actions/workflows/checks.yml"><img alt="Automatic checks of the logic, not of the game" src="https://github.com/sec0nd0pini0n/the-football-executive/actions/workflows/checks.yml/badge.svg?branch=main"></a>
  <a href="LICENSE"><img alt="All rights reserved" src="https://img.shields.io/badge/licence-all%20rights%20reserved-292D29?labelColor=202820"></a>
</p>

**The Football Executive** is an original interface redesign for Football Manager 2027. It should feel like running a great football club from its executive offices: quiet, precise, with everything that matters in view.

> [!IMPORTANT]
> The project is in **early development. There is nothing to download or install yet.** Everything below called "planned" does not exist today.

## Vision
- **More than new colours.** Pages are laid out anew: clear order, strong portraits, figures that line up.
- **See it, don't scroll for it.** Designed for a 13-inch laptop first, with room to grow on large screens.
- **One design language** for every screen, with the same navigation and the same parts.
- **The game stays whole.** FM's own functions, actions and data keep working.
- **Honest data.** A value that FM does not give is shown as "not known", never guessed.
- **Light on the computer.** Speed is measured at every step.

## Planned screens
| Screen | Idea |
|---|---|
| **Player Dossier** | A player's profile as a dossier: portrait, attributes, season, contract, development |
| **First-Team Roster** | The squad by role, availability, contracts and statistics, with FM's own table inside |
| **Executive Report** | The club at a glance: league, fixtures, finances, honours, facilities |

Details are in the [plan for the three flagship screens](docs/FLAGSHIP_SCREENS_PLAN.md).

## The direction
| | |
|---|---|
| [Global navigation](docs/GLOBAL_NAVIGATION.md) | Sections on top, the pages of the open section at the side |
| [Three themes](docs/DESIGN_SYSTEM.md) | The Football Executive, Football Intelligence, Matchday |
| [Executive Launcher](docs/EXECUTIVE_LAUNCHER.md) | Your career first, your mods and their versions beside it |
| [Update Centre](docs/UPDATE_CENTRE.md) | What has a newer version. It installs nothing |
| [Screen first](docs/SCREEN_FIRST_DESIGN.md) | Whole pages in one view |

<p align="center"><img src="assets/concepts/direction/navigation-c-hybrid.png" alt="Club page with the planned navigation. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

<table><tr><td width="50%"><img src="assets/concepts/direction/theme-football-intelligence.png" alt="Theme Football Intelligence, concept mockup"></td><td width="50%"><img src="assets/concepts/direction/theme-matchday.png" alt="Theme Matchday, concept mockup"></td></tr><tr><td><img src="assets/concepts/direction/executive-launcher.png" alt="Executive Launcher, concept mockup"></td><td><img src="assets/concepts/direction/update-centre.png" alt="Update Centre, concept mockup"></td></tr></table>
<p align="center"><sub><b>Concept mockups — proposed design, not implemented features.</b></sub></p>

### The mood of the Player Dossier
<p align="center"><img src="assets/concepts/player-dossier-concept-5.png" alt="Concept picture of the Player Dossier, not a screenshot" width="85%"><br><sub><b>Concept picture made with AI, not a screenshot.</b> Nothing of this exists in the game yet, and the figures are invented. Names, likenesses and crests belong to their owners, who are not connected to this project.</sub></p>

[All six concept pictures](docs/CONCEPTS.md)

## Second Opinion × The Football Executive
<p align="center"><img src="assets/concepts/second-opinion-concept-duo.png" alt="Two pages side by side: the player on the left, Second Opinion on the right. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b> Made with ChatGPT (OpenAI). All figures are invented. Names, likenesses and crests belong to their owners, who are not connected to this project.</sub></p>

The player on the left, the advice on the right. A planned **premium integration** brings [Second Opinion](https://github.com/sec0nd0pini0n/second-opinion), the transfer, contract and loan adviser for FM27, into TFE's own pages: verdict, opening offer, your maximum, development, alternatives and more.

It is not available yet, and TFE works without it. **[Read about the collaboration and see all three mockups](docs/SECOND_OPINION.md)**

## Free, with early access for supporters
**The Football Executive is free.** That means the core and its stable public releases.

| | What you get |
|---|---|
| **Everyone** | The free TFE core and all stable public releases |
| **Ko-fi subscribers** (planned) | Early access to chosen test builds, previews and supporter updates |
| **Second Opinion × TFE** (planned) | A premium integration with its own paid access |

Subscriptions support the development. They don't lock the core away: early access means earlier, not instead. Subscriptions are not open yet, and no price is set. [More about support](docs/KO_FI_SUPPORT.md)

## How it works
```mermaid
flowchart LR
  FM["Football Manager 27"] --> Skin["Skin<br>colours, type, spacing<br>for the whole game"]
  FM --> Plugin["BepInEx plugin, C#<br>new layouts for chosen screens"]
  Skin --> UI["The Football Executive"]
  Plugin --> UI
  Plugin -. "if anything fails" .-> Back["FM's own page comes back"]
```
No game file is changed. Portraits are drawn by FM's own portrait part, so facepacks are meant to keep working. More in [system architecture](docs/SYSTEM_ARCHITECTURE.md).

## Where the project stands
| Part | State |
|---|---|
| Technical study of FM 27 | Done |
| Player page experiment, version 1 | Run once in the game, on a Mac |
| Player page experiment, version 2 | Built, waiting for its test in the game |
| Skin, components, finished screens | Not started |

### First result in the game
The experiment is a plain test view, not the design. On 20 December 2026, in FM 27.2.1 on a Mac:

| Question | Result |
|---|---|
| Can our own view live inside FM's player page? | **Yes.** Shown 11 times, and FM's page was given back 11 times without an error |
| Does the facepack portrait work? | **Yes,** for the player checked. It was too small |
| Can we open FM's contract page, and go back? | **Yes,** for the right player, confirmed by the owner |
| Did anything crash? | No |
| What went wrong? | The name was shown as code, and one frame took about half a second. The cause of that is not known yet |

The full notes are with the [experiment](experiments/player-page/README.md).

## Compatibility
| | State |
|---|---|
| Mac with Apple Silicon, Steam | The experiment ran |
| Windows, Steam | Planned, **not tested yet** |
| Windows, Epic | Not known |
| Mac with Intel, Game Pass | Not planned |

## Roadmap
| Phase | Label |
|---|---|
| 1 Foundation | In development |
| 2 Executive experience | Planned, parts in research |
| 3 Recruitment and transfers | Planned, parts in research |
| 4 Football intelligence | Research |
| 5 The complete executive interface | Long-term vision |

Each phase ends with a check, not a date: see the [roadmap](ROADMAP.md).

## Find your way
[Development board](https://github.com/users/sec0nd0pini0n/projects/2) · [Discussions](https://github.com/sec0nd0pini0n/the-football-executive/discussions) · [All documents](docs/README.md) · [Folders](docs/REPOSITORY_STRUCTURE.md) · [Design system](docs/DESIGN_SYSTEM.md) · [Changelog](CHANGELOG.md)

## Take part
Questions and open ideas are welcome in [Discussions](https://github.com/sec0nd0pini0n/the-football-executive/discussions); faults and clear requests as [issues](https://github.com/sec0nd0pini0n/the-football-executive/issues/new/choose). Outside code is not accepted yet. Please read [CONTRIBUTING.md](CONTRIBUTING.md) first, and [SECURITY.md](SECURITY.md) for anything that should not be public.

If you would like to support the work: **[ko-fi.com/sec0nd0pini0n](https://ko-fi.com/sec0nd0pini0n)**

## Emblem
<p align="center"><img src="assets/branding/emblem-concept.png" alt="Concept of the emblem: a gold shield with the letters TFE, a football and laurel" width="380"><br><sub>Concept, not final</sub></p>

## Who makes it
**sec0nd0pini0n** (second 0pini0n) is the founder and project owner. Two AI tools help: Claude (Anthropic) as development assistant and ChatGPT (OpenAI) as technical and product advisor. More in [CREDITS.md](CREDITS.md).

## Not official
A fan project, not connected to or endorsed by Sports Interactive or SEGA. Football Manager and its trademarks belong to their owners. This repository contains no game files and no facepacks. The only third-party crests are in the marked [concept pictures](docs/CONCEPTS.md); they will not be part of any release.

All rights reserved for now, see [LICENSE](LICENSE).
