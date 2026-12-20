# Design system

Luxury editorial and a football club's executive office: elegant, restrained, useful. These are decisions on paper; nothing has been seen in the game yet.

## Colours
| Name | Hex | Use |
|---|---|---|
| Midnight Forest | #111512 | Page background |
| Executive Green | #202820 | Panels |
| Deep Green | #29382E | Chosen row, open tab |
| Graphite | #292D29 | Input fields, table head |
| Warm Ivory | #EEECE5 | Main text; background of printed-style pages |
| Champagne | #D8D0BD | Headings, key figures |
| Antique Gold | #B49A65 | One accent per view: open tab, main action |
| Muted Grey | #92958E | Labels, secondary text |
| Success | #7EAA83 | Good |
| Warning | #C6A46C | Attention |
| Danger | #C87970 | Problem |

### Contrast, measured (4.5 is the minimum for normal text)
| Text | Midnight | Executive | Graphite | Deep Green | Ivory |
|---|---|---|---|---|---|
| Ivory | 15.6 | 12.8 | 11.8 | 10.5 | - |
| Champagne | 12.0 | 9.9 | 9.1 | 8.0 | 1.3 |
| Gold | 6.8 | 5.6 | 5.2 | 4.6 | 2.3 |
| Muted Grey | 6.1 | 5.0 | 4.6 | **4.1** | 2.6 |
| Success | 7.0 | 5.7 | 5.3 | 4.7 | 2.2 |
| Warning | 7.8 | 6.4 | 5.9 | 5.3 | 2.0 |
| Danger | 5.6 | 4.6 | **4.3** | **3.8** | 2.8 |
| Midnight | - | 1.2 | 1.3 | 1.5 | 15.6 |

Rules from this:
- Muted Grey is not used on Deep Green; Danger not on Deep Green or Graphite. Use Ivory text with a coloured mark there.
- On Warm Ivory only Midnight text is allowed. Status colours need darker versions before any light page is made.
- Warning and Antique Gold look alike. Gold never means a status, and a status always has a word or sign as well as a colour.
- Club colours appear only as a thin line or the crest, never behind text.

## Type
Roles are fixed, fonts are still open. Each must have an open licence that allows sharing, proper tabular figures and the needed letters.

| Role | Candidates (not checked in the game) | Size |
|---|---|---|
| Serif for names and page titles | Source Serif 4, Playfair Display | 40 / 28 / 20 |
| Sans for everything else | Inter, Source Sans 3 | 16 / 14 |
| Figures | The sans with tabular figures | 28 / 16 / 14 |
| Micro-labels | Sans, uppercase, wide spacing | 12 |

- Nothing under 12. Micro-labels are for metadata only, such as "CONTRACT UNTIL", and never uppercase in languages without capitals.
- Chinese and Korean use FM's own language font as fallback; the skin loader has that mechanism (Found).

## Layout
- 8-point steps: 4, 8, 16, 24, 32, 48.
- 12 columns at 1920 wide; 8 at 1280. Side margin 32.
- Panels are divided by 1-pixel lines and space. Corners 2 pixels. No shadows, no glass, no gradients.
- Table rows 36 high, dense view 28.
- One large thing per page: the portrait, the crest, or the table.

## Components
| Component | Contents | Used first in |
|---|---|---|
| Masthead | Portrait or crest, name in serif, one line of facts | Dossier, Report |
| Tabs | Text with a gold line under the open one | All three |
| Section | Title, line, content | All three |
| Figure | Label, large number, comparison | Report |
| Attribute row | Name, number, thin bar | Dossier |
| Ledger row | Label left, amount right, tabular | Report |
| Roster table | FM's table, restyled | Roster |
| Status mark | Sign, word and colour | Roster |
| Not known | A dash, with "not known" when pointed at | All |

## Motion
None on its own. A click answers at once.

## Accessibility
Colour never alone; contrast as above; keyboard focus always visible; click areas at least 32 pixels.
