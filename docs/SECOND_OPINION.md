# Second Opinion × The Football Executive

**Second Opinion's advice is coming to The Football Executive, as a premium integration.** TFE itself stays free. The Football Executive (TFE) shows you the player. Second Opinion tells you what to do about them. Together they share one page.

> [!IMPORTANT]
> **Planned, not available yet.** There is nothing to download or buy for this integration today. No price and no date are set.

<p align="center"><img src="../assets/concepts/second-opinion-concept-duo.png" alt="Two pages side by side: the player on the left, Second Opinion on the right. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

## The two projects
| | What it is | Today |
|---|---|---|
| **The Football Executive** | A new interface for Football Manager 27 | Early development |
| **[Second Opinion](https://github.com/sec0nd0pini0n/second-opinion)** | Advice on transfers, contracts and loans, in a window inside FM27 | Available as a beta, with a Free and a Paid version |

Both are made by sec0nd0pini0n.

### Second Opinion stays
The integration is an addition, **not a replacement**. Second Opinion Free and Paid go on as they are: same window, same settings and history, same download pages, own versions and update notice. It keeps getting fixes and support for new FM versions, and it never needs TFE.

## What is free and what is paid
| | Access |
|---|---|
| TFE core, stable public releases | **Free for everyone** |
| Chosen test builds, previews, supporter updates | Early access for Ko-fi subscribers (planned) |
| Second Opinion × TFE | Premium, with its own paid access (planned) |

A Ko-fi subscription supports the development of TFE. Whether and how it touches the premium integration will be written here first. No price is set.

## The design
Three mockups show where the design is going. They were made with ChatGPT (OpenAI) at the owner's request.

<p align="center"><img src="../assets/concepts/second-opinion-concept-dossier.png" alt="Player Dossier with Second Opinion beside it. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

The Duo page is at the top, the Recruitment Centre [further down](#the-recruitment-centre). The final look will be calmer, with fewer frames and symbols, and Second Opinion's own four verdicts: Excellent, Good, Doubtful, Avoid.

All figures in the mockups are invented. Names, likenesses and crests belong to their owners, who have no connection with this project and do not endorse it. They are not part of any release.

## Why
A transfer decision takes two things: the facts about a player, and a view on them. Today they sit in different places. The aim is one page where you read the player on the left and the advice on the right, and never have to search for either.

Two rules stay as they are in Second Opinion:
- **It advises, you decide.** It never fills in or submits an offer.
- **No guessing.** What the game doesn't say is shown as "not known".

## The Duo page
| Left: the dossier | Right: the advice |
|---|---|
| Portrait, name, position | Verdict, with the reasons |
| Attributes | Opening offer and your maximum |
| Contract and wage | Estimated value and contract advice |
| Season and career | Development, risks, alternatives |

Planned: the advice pane can be folded away or made wider, each side scrolls on its own, and on a small screen the two become tabs. Both sides always show the same player.

<p align="center"><img src="../assets/concepts/duo-concept.svg" alt="Concept drawing of the Duo page" width="100%"><br><sub><b>Concept drawing, not a screenshot.</b> Every value is made up.</sub></p>

It will not be Second Opinion's window placed on top. The advice becomes part of TFE's own pages, in TFE's design.

## The Recruitment Centre
<p align="center"><img src="../assets/concepts/second-opinion-concept-recruitment.png" alt="Recruitment Centre with a list of players and the advice for one of them. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

A calmer drawing of the same page, made for this project:

<p align="center"><img src="../assets/concepts/recruitment-concept.svg" alt="Concept drawing of the Recruitment Centre" width="100%"><br><sub><b>Concept drawing, not a screenshot.</b> Every value is made up.</sub></p>

Your targets in one list, each with its verdict and how sure it is. The chosen player's advice stands beside it, in the same form as on the Duo page. A player too little scouted says "not known", not a guess.

## What is planned
All of this belongs to the **premium integration**, not to the free core.

| Area | Planned content |
|---|---|
| Player Dossier | Verdict, strengths and weaknesses, development, contract and transfer advice |
| Recruitment | Comparison with players you choose, alternatives by type, nation and budget |
| Negotiation | Opening offer, maximum, payment structure, contract and agent advice |
| Loans | History, ratings of clubs and managers, where to send a player |
| Registration | Competition rules and free places |
| Transfer activity | History of offers and recommendations |
| Staff | The staff information Second Opinion already has |

Plans can change when something turns out not to work well inside the game.

## Advice where you need it
The aim for later: the same advice beside the page you are working on.

| You are | Beside it |
|---|---|
| Looking at a player | Verdict and the reasons |
| Offering a contract | Wage, length, agent |
| Buying or selling | Opening offer, your maximum, or a fair price |
| Lending or borrowing | Is it good for the player and for you |

The panel can be resized and folded, and the main recommendation stays in sight. It changes by itself with the player. **It never sends, accepts, refuses or confirms anything.** Which of these pages FM allows is still being researched.

## Order of work
1. TFE's own Player Dossier, with two panes (a first experiment with made-up data worked on a Mac)
2. The same on Windows
3. Verdict and offer advice in the right pane
4. Recruitment and negotiation
5. Loans, registration, transfer activity, staff

Each step ends with a test in the game, not with a date. The [roadmap](../ROADMAP.md) shows where TFE itself stands.

## Compatibility
| | State |
|---|---|
| TFE's experiment and Second Opinion running together, Mac with Apple Silicon, FM 27.2.1 | Worked in one short session on 20 December 2026 |
| The integration itself | Not built, so not tested |
| TFE on Windows | Not tested yet |

## Questions
**Is TFE free?** Yes: the core and its stable public releases.

**Will TFE work without the integration?** Yes. TFE's pages don't depend on it.

**I have Second Opinion Paid. Do I get the integration?** The terms for owners of Second Opinion Paid will be written here before anything is sold.

**Where will it be announced?** Here, in the [changelog](../CHANGELOG.md) and in the [Discussions](https://github.com/sec0nd0pini0n/the-football-executive/discussions). A download offered elsewhere under this name is not from this project.

**Will the source of the integration be public?** No. This repository holds TFE itself; the premium integration is developed privately.

---
Unofficial fan projects, not connected to or endorsed by Sports Interactive or SEGA.
