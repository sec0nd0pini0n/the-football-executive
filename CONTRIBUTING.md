# Contributing

The project is in its study phase and not open for outside code yet. Ideas and corrections are welcome.

## Who decides
sec0nd0pini0n (second 0pini0n), the project owner, decides what is accepted, merged and released. Roles are in [CREDITS.md](CREDITS.md).

## Asking or reporting something
Questions and open ideas go in [Discussions](https://github.com/sec0nd0pini0n/the-football-executive/discussions). For a fault or one clear request, choose a form under [Issues](https://github.com/sec0nd0pini0n/the-football-executive/issues/new/choose). Security problems go through [SECURITY.md](SECURITY.md). Remove your name and folder paths from logs and pictures first.

## Branches
- `main` always builds and is never force-pushed. Changes reach it by pull request.
- Work happens in short branches: `study/…`, `feature/…`, `fix/…`, `docs/…`, `chore/…`. One feature per branch. Finished steps are pushed there directly.
- Releases are tags, see [docs/RELEASES.md](docs/RELEASES.md).
- Where code belongs: [docs/REPOSITORY_STRUCTURE.md](docs/REPOSITORY_STRUCTURE.md).

## Commits
`type: what changed`, in plain English. Types: `feat`, `fix`, `docs`, `test`, `perf`, `refactor`, `chore`. Commit small, working steps.

## Before every commit
Run `sh tools/check-public.sh`. To run it automatically: `git config core.hooksPath tools/hooks`.

## Work made with AI tools
Allowed, under the same rules as any other work:
- Say so in the pull request, and name the tool.
- The person who sends it has read, understood and tested it, and answers for it.
- Never state that something works in FM unless it was seen in the game.
- An AI tool is never listed as a person, contributor or owner.

The detailed rules for AI tools are in [docs/CLAUDE_CODE_RULES.md](docs/CLAUDE_CODE_RULES.md).

## Names
Use the public name you want to be known by. The owner is always named sec0nd0pini0n or second 0pini0n. Real names are never added for anyone, in files or commit messages, unless that person asks for it.

## Never commit
Game files or anything taken out of them (assemblies, bundles, layouts, style sheets, images, fonts), decompiled code, facepacks, logos, save files, logs, passwords, tokens, or personal details such as names, emails and home folder paths. The concept pictures in `assets/concepts` are the only exception for logos, decided by the owner.
