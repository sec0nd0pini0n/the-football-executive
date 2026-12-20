# Design system

A football club's executive office: elegant, restrained, useful. **These are decisions on paper.** No theme exists in the game yet.

## Three themes, one system
Every screen is built once. A theme changes colours, type, surfaces and the look of a chosen or pressed part. It never moves anything, so you don't have to learn a page twice.

| | The Football Executive (default) | Football Intelligence | Matchday |
|---|---|---|---|
| Feeling | The director's office | The analysis room | The broadcast |
| Headings | Serif | Sans, strong | Narrow capitals |
| Sections | Thin lines and space | Filled panels, soft corners | White title bars, square corners |
| Accent | Antique Gold | Electric Blue, a little gold | White; the competition's colour as a band |
| Corners | 2 | 8 | 0 |

<p align="center"><img src="../assets/concepts/direction/navigation-c-hybrid.png" alt="Club page in the default theme. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

<p align="center"><img src="../assets/concepts/direction/theme-football-intelligence.png" alt="The same club page in the theme Football Intelligence. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

<p align="center"><img src="../assets/concepts/direction/theme-matchday.png" alt="The same club page in the theme Matchday. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

### Colours by their job
Screens ask for a job, never for a colour. That is what makes three themes possible.

| Job | The Football Executive | Football Intelligence | Matchday |
|---|---|---|---|
| `page` | Midnight Forest #111512 | Deep Navy #101827 | Pure Black #101010 |
| `panel` | Executive Green #202820 | Charcoal #202936 | #1C1C1C |
| `chosen` | Deep Green #29382E | #2A3649 | Graphite #292929 |
| `field` | Graphite #292D29 | #182234 | Graphite #292929 |
| `line` | #3A443C | #33415A | #3D3D3D |
| `text` | Warm Ivory #EEECE5 | Cool White #F1F3F6 | Bright White #F5F5F5 |
| `heading` | Champagne #D8D0BD | Cool White #F1F3F6 | Bright White #F5F5F5 |
| `quiet` | #A3A69F | #A4AEBE | Silver #A6A6A6 |
| `accent` (marks, lines) | Antique Gold #B49A65 | Electric Blue #3978D5 | Bright White #F5F5F5 |
| `accent-text` | Antique Gold #B49A65 | #7DAEF2 | Bright White #F5F5F5 |
| `button` / its text | #B49A65 / #111512 | #3370CB / #FFFFFF | #F5F5F5 / #101010 |
| `good` | #7EAA83 | #6FB58A | #79C08A |
| `attention` | #C6A46C | #D3B06B | #E0B85C |
| `problem` | #D98A81 | #E38C85 | #EF8B83 |
| `competition` | Not used | Not used | Set for each competition, a neutral one if unknown |

Named colours are the owner's. The unnamed ones were added where a job had no colour or the named one could not be read.

### Can it be read? Lowest contrast of each job
Measured against page, panel, chosen row and field. 4.5 is the minimum for normal text.

| Job | The Football Executive | Football Intelligence | Matchday |
|---|---|---|---|
| `text` | 10.5 | 11.0 | 13.3 |
| `quiet` | 5.0 | 5.4 | 6.0 |
| `accent-text` | 4.6 | 5.4 | 13.3 |
| Text on `button` | 6.8 | 4.9 | 17.5 |
| `good` | 4.7 | 5.0 | 6.7 |
| `attention` | 5.3 | 5.9 | 7.8 |
| `problem` | 4.7 | 4.9 | 6.0 |

Three colours needed help:
- **Electric Blue** reaches only 2.8 to 4.1 as text. It stays for marks and lines; text uses the lighter blue, buttons a slightly darker one.
- **Muted Grey #92958E** reaches 4.1 on Deep Green. For text, `quiet` is a little lighter.
- **Danger #C87970** reaches 3.8 on Deep Green. `problem` is a little lighter.

### Choosing a theme
Planned: three small previews in TFE's settings, the change at once and without a restart, the choice kept for the next start. If the stored choice can't be read, the default is used. Whether FM can change it without a restart is to be shown by a prototype.

## Rules for colour
- All three themes are dark. A light page would need its own, darker status colours first.
- Warning and Antique Gold look alike. Gold never means a status, and a status always has a word or sign as well as a colour.
- Club and competition colours appear only as a band, a thin line or the crest, never behind text.

## Type
Roles are fixed, fonts are still open. Each must have an open licence that allows sharing, proper tabular figures and the needed letters.

| Role | Candidates (not checked in the game) | Size in FM's units |
|---|---|---|
| Names and page titles | Executive: Source Serif 4, Playfair Display. Intelligence: the sans, strong. Matchday: a narrow sans, still to be found | 54 to 92 |
| Section titles | The same | 21 to 31 |
| Text and figures | Inter, Source Sans 3, with tabular figures | 19 |
| Quiet text, table heads | The same | 17 |

- **Nothing under 17.** On a 13-inch MacBook Air, 17 units are 12 points, about 2.4 mm. The earlier limit of 12 units would have been 1.7 mm there. [Why that screen decides](SCREEN_FIRST_DESIGN.md)
- Capitals only for headings in Matchday, and never in languages without capitals.
- Chinese and Korean use FM's own language font as fallback; the skin loader has that mechanism (Found).

## Layout
- 8-point steps: 4, 8, 16, 24, 32, 48.
- Page area of the reference screen: 2090 x 1227 units below FM's two menu rows. Side margin 36.
- Sections are divided as the theme says. No glass, no glow.
- Table rows 36 high. There is no smaller view: it could not be read on a 13-inch screen.
- One large thing per page: the portrait, the crest, or the table.

## Components
| Component | Contents | Used first in |
|---|---|---|
| Masthead | Portrait or crest, name in serif, one line of facts | Dossier, Report |
| Tabs | Text with an accent line under the open one | All three |
| Section | Title, line, content | All three |
| Figure | Label, large number, comparison | Report |
| Attribute row | Name, number, thin bar | Dossier |
| Ledger row | Label left, amount right, tabular | Report |
| Roster table | FM's table, restyled | Roster |
| Status mark | Sign, word and colour | Roster |
| Not known | A dash, with "not known" when pointed at | All |

## Motion
None on its own. A click answers at once. Folding a menu may take up to 0.12 seconds, and none when reduced motion is chosen.

## Accessibility
Colour never alone; contrast as above; keyboard focus always visible; click areas at least 32 pixels.
