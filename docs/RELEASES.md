# Releases

**There is no release yet.** This page says how it will work.

Versions follow [semantic versioning](https://semver.org): `MAJOR.MINOR.PATCH`, with a stage behind it until the first stable version.

| Stage | Example | Who it is for | Published? |
|---|---|---|---|
| Experimental | `0.0.2` | The owner's own tests | Never |
| Alpha | `v0.1.0-alpha.1` | A few testers who accept faults | GitHub pre-release |
| Beta | `v0.5.0-beta.1` | Anyone who wants to help test | GitHub pre-release |
| Stable | `v1.0.0` | Everyone | GitHub release |

## Who gets what
The core is free, and so is every stable public release. Ko-fi subscribers are planned to get chosen alpha and beta builds earlier. The premium integration with Second Opinion has its own access, its own version numbers and its own releases. Nothing is open yet.

## Announcing a version
TFE will tell its users about new versions by [a small file in this repository](UPDATE_NOTICES.md), changed as the last step of a release. Alpha versions go to the experimental channel, beta to beta, stable to stable.

## Before any published version
1. The owner decides to publish it.
2. All automatic tests pass.
3. The [test list by hand](TESTING_STRATEGY.md) passed in FM, on every system the version names. FM version, system and date are written down.
4. Switching off and removing the mod gives FM back as it was.
5. The package was checked: no game files, no facepacks, no logos, no personal details, every font with its licence.
6. `CHANGELOG.md` says what is new and what is known not to work.
7. Tag on `main`, release notes, and the fingerprint (SHA-256) of every file.

A published version is never replaced. A fault gets a new version.
