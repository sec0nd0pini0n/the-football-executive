# Technical reconnaissance

Studied on 20 December 2026 on one Mac (Apple M2, 8 GB, macOS 27.3) with FM 27.2.1, game closed. Windows facts come from logs of an earlier plugin by the same author.

Grades used in every document:
- **Verified**: ran in the game and was seen in a log or on screen.
- **Found**: present in the game's files or type list, not run by this project.
- **Experiment**: looks possible, must be tried.
- **Unknown** / **Not available**.

## Environment
| Question | Answer | Grade |
|---|---|---|
| Game version | 27.2.1.2536568 | Verified |
| Engine | Unity 6000.3.18f1, custom build | Verified |
| Scripting | IL2CPP, so no managed game assemblies; plugins use generated interop assemblies | Verified |
| Plugin loader | BepInEx 6 (be.788 on Mac, be.793 on Windows) loads .NET 6 plugins | Verified |
| Mac | Runs natively on Apple Silicon (arm64), from a mod-ready copy of the app and with a runtime fix for changed function signatures | Verified |
| Intel Mac | The game file also holds Intel code, but the loader used here needs Apple Silicon | Not available with this loader |
| Windows | Windows 11 x64, FM 27.0.0 and 27.2.1, Steam | Verified |
| Epic | Not tested | Unknown |
| Game Pass | Not planned | Not available |

## User interface
| Question | Answer | Grade |
|---|---|---|
| Framework | Unity UI Toolkit | Verified |
| Page layouts | About 7,460 compiled layouts in asset bundles; readable, with names and classes | Found |
| Registered pages | 635 page definitions, each with a layer (menu, report, card, dialog) and named parameters | Found |
| Style sheets | About 170, with about 1,750 named design variables | Found |
| UXML text files | Not shipped, only the compiled form. Unity cannot compile UXML in a running game, so our layouts are built in C# or shipped as a bundle | Found |
| Grid pages | Squad, Club and Player pages place tiles with the game's own scalable grid element | Found |

On this Mac another interface mod had changed some game bundles (13 of 586 carry a later date). Counts and layouts must be checked again on an unmodified installation.

## The game's own skin system
FM 27 has one, in the `FM.Lattice` assembly.
- A skin is a folder in the user's `skins` folder with a `skin.json` holding exactly two things, `Name` and `Sheets` (a list of style sheets). **Verified** with an existing skin.
- Sheets can load pictures and fonts that lie beside them. **Found**: the loader has texture and font lists and font family overrides with a fallback for the game language.
- The player chooses a skin in FM's preferences; the game has a reload event and a report on sheet errors. **Found**
- A skin **cannot** change layouts: there is no field for them. **Found**

So a skin alone can recolour and restyle, but not give new layouts.

## Adding our own interface
- A plugin can add its own UI Toolkit elements to the game's main panel, with text, pictures, input and scrolling, on Mac and Windows. **Verified**
- Hiding a page's content and showing ours inside the same page: **Verified** on the player page, one run on a Mac.
- Placing a compiled layout of the game inside ours: **Verified** with `PersonPicture`.

## Game data
The game hands out data through "bindings": ask an object for a named property, get the value in a callback.
- Reading the manager, club, team, players, colours, budgets, wages and many player values: **Verified**
- Properties listed: person 1,321, club 520, team 484, league 338, contract 130. **Found**; a name in the list does not prove that a value arrives or what it means.
- Ability and potential numbers: FM only hands them out with its In-Game Editor. Star ranges exist as separate properties.

### Dangers already seen in the game
1. Asking for properties on an edit-session object (offers, registration) **crashes** FM.
2. Throwing away a value or request while FM's queue still points to it **crashes** FM.
3. A Harmony hook on a UI method **crashed** FM.
4. Thousands of requests in one frame make the game stutter.

## Player portraits and facepacks
- The installed DF11 pack uses the classic scheme: a `config.xml` that maps a file to `graphics/pictures/person/<person number>/portrait`. Faces are 260 x 310 pixels. About 264,000 are installed. **Found**
- The game shows people with one shared widget, `PersonPicture`. It takes a `person` value and an optional `team`, and chooses between a manager portrait and a picture with a generated (newgen) source. **Found**
- Generated faces come from a separate portrait manager with its own cache. **Found**
- There are separate small, table and large versions; the player page header uses the same widget. **Found**
- Given a person, `PersonPicture` showed the picture of the installed DF11 pack by itself: **Verified** for one player.
- What is shown when no picture exists: **Unknown**.

**Consequence:** reuse `PersonPicture` and hand it a person. Never read the facepack folder or build a picture database.

## Opening pages
Pages are opened by a page manager with a page number and parameters. FM's own menu holds the numbers and parameters. Calling it from our plugin: **Experiment**.

## Changing game state
Reading never changes the career. Anything that changes it must go through FM's own buttons and dialogs. Whether a control of ours can safely trigger those is **Unknown**, so first versions open FM's own page.
