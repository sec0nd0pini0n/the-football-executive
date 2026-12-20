# Compatibility report

| Item | State |
|---|---|
| macOS on Apple Silicon, Steam, 27.2.1 | Plugins run (Verified). This project: player page experiment, versions 1 to 3, run |
| Windows, Steam, 27.2.1 | Plugins run (Verified). This project: not run yet |
| macOS on Intel | Not possible with the loader used here |
| Windows, Epic | Unknown |
| Game Pass | Not planned |
| FM update | Names of pages, classes and properties may change. Each screen checks what it needs and otherwise leaves FM's page alone |
| DF11 and other facepacks | Expected to work, because FM's own portrait widget is reused. Verified with DF11 for many players in the experiment |
| Logo and kit packs | Same approach |
| Other skins | Only one skin can be chosen at a time |
| Other interface plugins | May change the same pages. Detected where possible, then we step back |
| Second Opinion 0.7.35 | Works together with version 3 of the experiment: window, player and typing checked on a Mac |
| Saves | Nothing is written to a career |
| Languages | Texts from FM where possible. Own texts first in English; Chinese, Korean and Russian need fonts with those letters |
| Resolutions | FM has several layout sizes per page. To test: 1280x720, 1920x1080, 2560x1440, 2560x1664 (Mac), 3840x2160 |
| Two-team jobs, national teams, unemployed | Different pages and missing club values. FM's own page is shown until supported |

## After every FM update
1. Start without the plugin: does FM work? 2. Start with it: read the startup check. 3. Open the three flagship screens. 4. Note the version here.
