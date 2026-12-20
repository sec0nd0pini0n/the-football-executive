# Testing strategy

1. **Automatic tests (no game):** text and number formatting, sorting, layout maths, colour contrast, page recognition on sample names. Written before the code. GitHub runs them on Linux and Windows for every pull request. It can't build the plugin, which needs files made from an installed game, so a green check never means "works in FM".
2. **Startup check (in the game):** every type, page and property a screen needs is looked up once. Missing: the screen stays off and the log says why.
3. **Test list by hand**, for each screen on Mac and Windows:
   - Values equal FM's own page for five players or clubs.
   - Goalkeeper, injured player, youth player, free agent, player of another club, unknown values.
   - Faces: DF11, licensed, generated, missing.
   - Back, forward, navigation, right-click menu, Continue.
   - Change of save, main menu and back.
   - Smallest and largest resolution, long names, one non-Latin language.
   - Plugin removed: FM is as before.
4. **Performance:** frame time idle, opening, scrolling; memory after 50 pages. Nothing else running during a measurement.
5. **Safety:** tests use a copy of a career. The plugin never writes to a save.

A result counts only with the FM version, system, resolution and date, noted in `IMPLEMENTATION_STATUS.md`.
