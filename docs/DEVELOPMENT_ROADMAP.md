# Development roadmap

Each phase ends with a check, not a date.

| Phase | Content | Finished when |
|---|---|---|
| 1 Technical proof of concept | Study, player page experiment | All four questions below answered in the game, on Mac and Windows |
| 2 Player Dossier | Shared base (access layer, way back, first components, colours and type), then the dossier | Data equal FM's page, FM's functions intact, inside the time budget |
| 3 Squad management | First-Team Roster: table, availability, contracts, position map | Same |
| 4 Club Executive Report | League, fixtures, finances, honours, facilities | Same |
| 5 Global interface redesign | The skin for the whole game | Ten common screens readable, then all |
| 6 Competition, recruitment and tactical systems | Further screens | Each passes a feasibility check first |
| 7 Performance and compatibility | Screen sizes, facepacks, FM updates, both systems | Test list passed |
| 8 Public release | Package, guide, upkeep | Works on a computer that never had it |

The study is done (20 December 2026). Phase 1 is in progress; nothing after it has started. Tasks are in the [milestones](https://github.com/sec0nd0pini0n/the-football-executive/milestones).

## Premium integration with Second Opinion
Its own line of work, [described here](SECOND_OPINION.md). It starts only after the Player Dossier of phase 2 stands, and the phases above don't wait for it.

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
