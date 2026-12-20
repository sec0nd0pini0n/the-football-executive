# Contributing

The project is in its study phase and not open for outside code yet. Ideas and corrections are welcome as issues.

## Branches
- `main` always builds and is never force-pushed.
- Work happens in short branches: `study/…`, `feature/…`, `fix/…`, `docs/…`. One feature per branch.
- Releases are tags: `v0.1.0`.

## Commits
`type: what changed`, in plain English. Types: `feat`, `fix`, `docs`, `test`, `perf`, `refactor`, `chore`. Commit small, working steps.

## Before every commit
Run `sh tools/check-public.sh`. To run it automatically: `git config core.hooksPath tools/hooks`.

## Never commit
Game files or anything taken out of them (assemblies, bundles, layouts, style sheets, images, fonts), decompiled code, facepacks, logos, save files, logs, passwords, tokens, or personal details such as names, emails and home folder paths.
