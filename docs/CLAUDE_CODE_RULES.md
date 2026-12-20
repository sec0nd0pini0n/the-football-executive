# Rules for AI-assisted work

1. Read `IMPLEMENTATION_STATUS.md` first and update it last.
2. Never invent an FM name or function. Look it up and grade it: Verified, Found, Experiment, Unknown.
3. One unproven feature at a time. Test in the game before building on it.
4. Never ask edit-session objects for properties. No Harmony hooks on the UI. Release requests only through the shared access layer.
5. Never change game files, other mods, saves or graphics packs.
6. Never show made-up data. Not received means "not known".
7. Write the test before the code where the game is not needed.
8. Measure performance; don't assume it.
9. This repository is public: run `tools/check-public.sh`, name no other mods, add no personal details, nothing taken out of the game.
10. Do not install in the game or release without the owner's yes. Finished, checked work is pushed to its branch; `main` changes by pull request.
11. Say plainly what was not tested.
