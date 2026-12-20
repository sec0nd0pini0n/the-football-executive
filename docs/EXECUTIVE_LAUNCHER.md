# Executive Launcher

FM's start menu as the entrance to your office: your career first, the state of your mods beside it. **A proposal. Nothing of it is built.**

<p align="center"><img src="../assets/concepts/direction/executive-launcher.png" alt="Start page with the career on the left and the installed mods on the right. Concept mockup, not an implemented feature" width="100%"><br><sub><b>Concept mockup — proposed design, not an implemented feature.</b></sub></p>

## What it shows
| | |
|---|---|
| **Continue career, load game, new career** | The largest things on the page. They press FM's own buttons |
| Other entries of FM | Online, draft, national team, profiles, preferences and quit stay one click away |
| The Football Executive | Version, channel, newest version, last check |
| Installed mods | Name, author, installed and newest version, state, last check |
| Four counts | Found, update available, up to date, not known |

Everything fits on one page on a 13-inch screen. Only a long list of mods scrolls, inside its own place.

## Honest by rule
- **What is not known is called "not known".** Many mods give no version, and some no author. TFE doesn't guess from file names.
- Only a version that its maker published in an official place counts as "newest".
- "Works with your FM version" appears only if the maker says so.
- TFE installs, changes and removes nothing.

## What TFE can recognise
| | Name | Installed version | Newest version |
|---|---|---|---|
| The Football Executive | Yes | Yes | Yes, from its own file |
| Second Opinion, Free and Paid | Yes | Yes | Yes, from its public version file |
| Other mods made as BepInEx plugins | Yes | Yes | Only with an official source |
| FM skins | Yes, as written in the skin | Usually not given | Only with an official source |
| Changed game files | No | No | No |

Based on files that were read, not on a running version.

## Steps
1. A small "Installed mods" page in TFE's settings.
2. The same list beside FM's start menu, which leaves room at the right.
3. The full Launcher, only if FM's own buttons work from it without a fault.

If the Launcher can't start within its time, or anything fails, FM's normal start menu is there. **The Launcher never stands between you and your career.**

## Not known yet
- Whether FM gives the club, date and table place of the last career before it is loaded. If not, the page shows only what FM itself shows there.
- Whether the start menu can be covered and given back as safely as the player page.
- Windows.
