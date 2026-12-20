# Risk register

| # | Risk | Chance | Harm | Answer |
|---|---|---|---|---|
| 1 | FM's pages cannot safely hold our view | Medium | High | Proof of concept first; fallback in the roadmap |
| 2 | Crash through data requests | Medium | High | One access layer with the known rules; long test sessions |
| 3 | An FM update changes names | High | Medium | Startup check per screen; FM's page as fallback |
| 4 | The scope is too large: 635 pages | High | High | Skin for all, rebuild only a few; a phase at a time |
| 5 | Slow game on weak computers | Medium | High | Budget in the architecture, measured at every screen |
| 6 | Facepacks stop working | Low | High | Only FM's own portrait widget |
| 7 | Copyright: game files, logos, fonts | Medium | High | Nothing from the game in the repository; check script before commits |
| 8 | Personal details in a public repository | Low | High | Private GitHub address, check script |
| 9 | Wrong or guessed numbers | Medium | High | "Not known" instead of a guess; compare with FM's page |
| 10 | Functions lost in a rebuilt screen | Medium | High | List of FM's functions per screen; a way back to FM's view |
| 11 | Windows and Mac differ | Medium | Medium | Test both before a screen counts as done |
| 12 | Clash with other interface mods | Medium | Medium | Detect and step back |
| 13 | Low contrast in the palette | Certain in places | Medium | Allowed pairs in the design system |
| 14 | The publisher objects to mods | Low | High | Unofficial notice, no game files, no changed game bundles |
