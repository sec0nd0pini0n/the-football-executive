# Update notices

How TFE will tell you about a new version. **This is a design. Nothing of it is built, and no version file is online yet.**

## What you will see
```text
THE FOOTBALL EXECUTIVE
A new version is available.

Installed   0.5.0-beta.1
Available   0.5.0-beta.2

What's new
  Improved player dossier
  Better navigation

[ View update ]   [ Remind me later ]
```
- In a corner, once per session, never during a match or while FM is working. It doesn't take the keyboard.
- **View update** opens the official page in the browser. TFE downloads and installs nothing.
- **Remind me later** hides it for three days. A still newer version shows at once.
- A switch in TFE's settings turns the check off. Then nothing is asked at all.

## How it works
1. TFE starts. After FM has finished loading its menu, a background task begins. FM never waits for it.
2. If the last successful answer is less than 12 hours old, it is used and nothing is asked.
3. Otherwise TFE asks **once** for one small file in this repository. If the file hasn't changed, GitHub says only that.
4. The answer is checked and stored in TFE's own folder.
5. If there is a newer version on your channel, the notice appears.

Nothing about you, your computer or your career is sent. As with any web request, GitHub sees the network address it comes from.

## The version file
Proposed place: `updates/versions.json` on `main`, read over HTTPS from GitHub's raw file address.

```json
{
  "format": 1,
  "products": {
    "tfe": {
      "stable": null,
      "beta": {
        "version": "0.5.0-beta.2",
        "date": "2027-03-01",
        "fm": ["27.2"],
        "oldest": "0.5.0-beta.1",
        "important": false,
        "notes": { "en": ["Improved player dossier", "Better navigation"] }
      },
      "experimental": null
    }
  }
}
```
The values are an example.

| Field | Meaning | Rule |
|---|---|---|
| `format` | Layout of the file | Unknown number: no notice. Additions don't change it |
| `version` | Newest on this channel | `1.2.3`, `1.2.3-beta.4` or `1.2.3-alpha.4`, nothing else |
| `date` | Release date | Day only |
| `fm` | FM versions it was tested on | If yours isn't listed, the notice says so |
| `oldest` | Oldest version still supported | Below it, the notice says "no longer supported" |
| `important` | For serious faults | The notice ignores "later" until the next start. **It never blocks TFE or FM** |
| `notes` | What's new | Up to 5 lines of 80 letters, per language, English if yours is missing |

There is **no address in the file**. The official page is fixed in the plugin, so a changed file can't send anyone elsewhere. "Mandatory" updates don't exist: a mod should not lock someone out of their game.

## Channels
| Channel | Gets | For |
|---|---|---|
| Stable | Stable versions | Everyone, from 1.0 on |
| Beta | Beta and stable | People who help test |
| Experimental | Alpha, beta and stable | A few testers who accept faults |

TFE starts on the channel of the version installed. Development builds are never announced: a notice exists only when the owner changes the file, by pull request, as the **last** step of a release.

## Why a file and not GitHub Releases
| | A file in the repository | GitHub's Releases interface |
|---|---|---|
| Requests without signing in | No fixed number published; GitHub has tightened its limits | 60 per hour for each network address |
| Pre-releases | Own channels | "Latest" leaves them out; the whole list would have to be read |
| Announcing later than uploading | Yes | No, it is visible at once |
| FM versions, short notes | Yes | Only hidden in free text |

Releases stay the place for downloads. The file only says that there is one.

## When something goes wrong
| Case | What happens |
|---|---|
| No internet, slow answer (8 seconds), or GitHub refuses | Line in the log, no second try before the next start. The last stored answer may still be used |
| File broken, larger than 16 KB, or with an unknown layout | Ignored as a whole. The last good answer stays |
| The same or an older version | No notice |
| Text with formatting signs | Shown as plain text |
| Stored file broken | Treated as if there were none |

## Versions are compared as numbers
`0.10.0` is newer than `0.9.0`. `0.5.0` is newer than `0.5.0-beta.2`, which is newer than `0.5.0-beta.1`, which is newer than `0.5.0-alpha.9`.

## Before it counts as done
Automatic tests for comparing, reading, channels, storing and every row of the table above. In the game, on Mac and Windows: newer version, same version, no internet, broken file, "later", switched off, and the time it costs per frame.
