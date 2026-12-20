# Plan for the three flagship screens

Starts only after the proof of concept passed. Property names and grades: [GAME_API_INVENTORY.md](GAME_API_INVENTORY.md).

## Step 0: shared base
1. Plugin project, startup check, log, off switch per screen.
2. Access layer: requests, safe release, frame budget. Tests for the release order.
3. `ScreenWatcher` and the way back to FM's content.
4. Components: Section, Tabs, Figure, Not known, Portrait.
5. Skin with the colour variables.

Done when an empty view opens and closes 50 times without an error.

## 1. Squad Overview: the First-Team Roster
Built second (phase 3). FM's own table already does sorting, views and scrolling.

**FM pages:** `TeamSquadReport`, `SquadScreen`.

| View | Way | State of the data |
|---|---|---|
| Roster | FM's table restyled, our masthead above | Columns come from FM |
| Statistics | FM's table with another view | Same |
| Contracts | Same | Wage and value Verified, expiry Found |
| Availability | Own list: injured, banned, tired | Found |
| Position map | Own pitch with players by natural position | Position Verified |
| Depth chart | Own view from FM's depth data | Found, shape unknown |

Steps: (a) masthead and restyled table; (b) tabs; (c) availability; (d) position map; (e) depth chart after a study.
**Must stay:** sorting, FM's views, multi-select, right-click, quick pick, drag.

## 2. Player Profile: the Player Dossier
Built first (phase 2), because the experiment already works on this page.

**FM pages:** `PlayerReport`, `PlayerReportPerformance`, `PlayerReportPersonal`.

```text
+-------------+--------------------------------------------+
|             |  Name in serif                             |
|  portrait   |  age, nationality, position, foot          |
|  (FM's own) |  club, squad status      VALUE     WAGE    |
+-------------+--------------------------------------------+
| Overview | Attributes | Performance | Development | ...  |
+----------------------+----------------------+------------+
| Technical            | Mental               | Physical   |
+----------------------+----------------------+------------+
| Season figures       | Condition, injuries  | Contract   |
+----------------------+----------------------+------------+
```

| Tab | First version | State of the data |
|---|---|---|
| Overview | Own | Mixed |
| Attributes | Own, with FM's hidden or ranged values shown as FM shows them | Found |
| Performance | Own | Found |
| Medical | Own | Found |
| Career | Own | Found |
| Development | Own, after a study of the history value | Found, shape unknown |
| Contract | Own for reading; every action opens FM's page | Found |
| Comparison | Opens FM's comparison first | Found |

**Special care:** scouted players have attribute ranges or unknown attributes. The dossier must never show more than FM shows.
**Must stay:** player actions menu, right-click, next and previous player.

## 3. Club Overview: the Executive Report
Last, because it needs the most different data.

**FM pages:** `ClubScreen` for the user's club, `ClubSite` for others.

| Part | State of the data |
|---|---|
| Crest | FM's own widget, to be found |
| Name, colours, reputation, budgets | Verified |
| League place, form, next five fixtures | Found |
| Balance, wages, sponsors | Found |
| Attendance, honours, records, facilities | Found |
| Squad valuation | Unknown as a total. Shown as FM's average value until found |
| Board confidence | Unknown as one figure. Link to FM's Club Vision page |
| Stadium name and picture | Unknown |

Steps: (a) masthead, league, form, fixtures; (b) finances as a ledger; (c) honours, history, facilities; (d) unknown parts.
**Other clubs:** only what FM shows for them; private finances stay hidden.

## A screen is done when
All data match FM's page, nothing FM could do is lost, the hand test list passed on Mac and Windows, the time is in the budget, and the documents are updated.
