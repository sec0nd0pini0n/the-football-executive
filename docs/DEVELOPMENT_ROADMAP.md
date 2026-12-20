# Development roadmap

Each phase ends with a check, not a date.

| Phase | Content | Finished when |
|---|---|---|
| 0a Study | Documents | Done, 20 December 2026 |
| 0b Proof of concept | See below | All four questions answered in the game, on Mac and Windows |
| 1 Design system | Skin with colours and type, core components | Ten common screens readable; components shown on a test page |
| 2 Flagship screens | Roster, Dossier, Executive Report, in this order | Real data, FM functions intact, inside the performance budget |
| 3 Major screens | Tactics, recruitment, competitions, training, finances | Each passes the feasibility check first |
| 4 Further screens | Matchday, media, staff, history | Same |
| 5 Compatibility | Resolutions, facepacks, updates, both systems | Test list passed |
| 6 Release | Package, guide, upkeep | Works on a computer that never had it |

## Smallest proof of concept
On the **player page only**, a plain panel with no design that shows: the player's real name, **FM's own portrait widget with the DF11 face**, one real number, and a button back to FM's view.

| Question | Passed when |
|---|---|
| P1 Whose page is it? | Name is right for five players, also of other clubs |
| P2 Can our view live in FM's page? | FM's content is hidden and comes back; back button and navigation work |
| P3 Does FM's portrait work in our layout? | DF11 face, licensed face, generated face and a missing face look as in FM |
| P4 Can we open FM's pages? | The button opens FM's contract page for the same player |

Also measured: time per frame, memory, 50 pages opened and closed without a crash.

**If P3 fails:** leave FM's portrait where it is and build around it. **If P2 fails:** skin only, plus a separate window for the dossier; the goals must then be discussed again.

## Open decisions
1. Installer or folders to copy by hand.
2. Final licence.
3. Fonts.
