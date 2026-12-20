# Global navigation

How you will move through the game in TFE. **A proposal. Nothing of it is built, and FM's own menu stays until a prototype has proved the new one.**

Three questions must always have an answer on the screen: where am I, how do I get back, how do I get elsewhere.

## What FM has today
Read from FM 27.2.1's own files. FM has six main sections, each with up to three levels, plus back and forward, search, saved pages and a list of recent pages.

| FM's section | Examples of what is inside |
|---|---|
| Portal | Messages, calendar, news, competitions, career, player database, shortlists |
| Squad | Teams, registration, captains, dynamics, loans, youth |
| Tactics | Overview, set pieces, opposition, data hub |
| Recruitment | Scouting, planner, transfer room, transfers, shortlists, staff search |
| Training | Schedule, individual, mentoring, medical centre |
| Club | Profile, vision, board, supporters, staff, finances, history |

The menu is different for a club manager, a national team manager and someone without a job. Competitions come from your career, so **no league or cup is ever written into TFE.**

## Three ways compared
### A. Executive top bar
<p align="center"><img src="../assets/concepts/direction/navigation-a-top-bar.png" alt="Top bar with an open menu. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

### B. Collapsible sidebar
<p align="center"><img src="../assets/concepts/direction/navigation-b-sidebar.png" alt="Sidebar with all sections. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

### C. Adaptive hybrid
<p align="center"><img src="../assets/concepts/direction/navigation-c-hybrid.png" alt="Top bar with sections and a side menu for the open section. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

| | A. Top bar | B. Sidebar | C. Hybrid |
|---|---|---|---|
| Page area left on a 13-inch Air | 100 % | 90 % open, 100 % folded | 92 % open, 100 % folded |
| Clicks to a page of the same section | 1 to 2 | 1 | 1 |
| Clicks to a page of another section | 2 | 2 | 2 |
| Pages of the section always in sight | Only as far as the row reaches | Yes | Yes |
| Covers the page while you look | Yes, the menu opens over it | No | Only for other sections |
| Long words in other languages | Tight with ten sections | Good | Tight on top, good at the side |
| Deep sections such as Recruitment | Large menus | A long list, may need scrolling | Good |
| Work and risk | Least | More | Most |

Page area compares with FM today: 2090 x 1227 units. B and C gain the second menu row (30 units) and lose width.

## Recommendation: C, in steps
The hybrid answers "where am I" best, because the pages beside yours stay in sight. It costs a tenth of the width, so on a 13-inch screen the side menu **folds by itself** on pages that need the room, such as the player and the squad table.

It is also the most work. So it is built in an order where each step is useful alone:
1. **Side menu only**, beside FM's own top bar. If it fails, nothing is lost.
2. **Top bar** with TFE's sections, when step 1 is stable.
3. If step 2 fails its test, TFE stays at step 1. That would still be a good result.

## The side menu
<p align="center"><img src="../assets/concepts/direction/navigation-menu-states.png" alt="The menu with names, with signs, and hidden. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

Names, signs only, or hidden. Your choice is kept. The way back is always there: a button, the edge of the screen and a key.

## Sections and where they lead
These are TFE's groups. Each entry opens a page that FM really has. A row marked "no page" is left out of the menu.

| TFE | Opens in FM | Note |
|---|---|---|
| **Club**: overview, information, board, vision | Club: overview, profile, board, vision | |
| **Squad**: first team, reserves, youth, registration | Squad, per team | Squad depth is part of other pages |
| **Tactics**: overview, set pieces, match preparation | Tactics; Training for match preparation | Formations and team instructions are inside the overview |
| **Recruitment**: centre, search, shortlist, scouting | Recruitment, player database | Comparison opens from a player |
| **Transfers**: activity, room, loans, history, clauses | Recruitment: transfers, transfer room; Squad: loans | **No page** for negotiations: they open from a player or a message |
| **Development**: training, individual, youth, mentoring | Training; Squad: youth | |
| **Competitions**: yours | Portal: competitions | From your career. Fixtures: the calendar and schedule |
| **Staff**: overview, search, responsibilities, medical | Club: staff; Recruitment: staff search; Training: medical centre | |
| **Finance**: summary, income, wages, sponsorship | Club: finances | |
| **Media**: messages, news | Portal | **No page** for press conferences: they come as an event |

FM's portal has no group of its own in this list, though many people start there. Proposal: **the crest at the top left opens it.** Career, manager profile and saved pages must also keep a place. The prototype checks that every page in FM's own menu can still be reached.

## Behaviour
| | Rule |
|---|---|
| Where am I | Section marked on top, page marked at the side, and one line such as `Club / Overview` |
| Back | FM's own history. TFE keeps no second one |
| Menus | Open on a click, not by pointing. Escape or a click outside closes |
| Keyboard | Arrows move, Enter opens, Escape closes. FM's shortcuts keep working |
| Signs without names | The name appears when pointed at or reached by key |
| Marking | Colour, bold type and a line, never colour alone |
| FM is working, or a match is on | TFE's menu steps back; FM decides |
| Continue, search, date | Stay FM's own and in their place |
| Anything fails | FM's menu comes back |

## What is not known yet
- Whether FM's menu can be hidden and given back safely. **Only a prototype can tell.**
- Whether pages opened this way behave exactly as from FM's menu.
- How national teams and managers without a club look in these groups.
- Anything on Windows.
