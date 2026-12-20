# UI asset inventory

Names and counts only. No game asset is copied into this repository.

## In the game
| Asset | Count | Use for us |
|---|---|---|
| Compiled layouts | about 7,460 | Recognise pages; reuse small widgets in place |
| Page definitions | 635 | Page names, layers, parameters |
| Style sheets | about 170 | Class and variable names for the skin |
| Design variables | about 1,750 | The skin's main lever |
| Icon sets | 1x to 4x | Used where they are, by class name |

## Useful variable families
`--colours-ui-…`, `--colours-ui-text-…`, `--colours-brand-foundation-…`, `--global-text-…`, `--global-background`, `--cards-background`, `--layout-modules-block-…`, `--layout-modules-tiles-…`, `--data-tables-…`, `--buttons-…`, `--typography-…`.

Variables are the first choice: they reach many screens and survive updates better than class names.

## Widgets worth reusing
| Widget | Why |
|---|---|
| `PersonPicture` | Facepacks, licensed and generated faces, right-click menu |
| `PlayerPortraitNameCell` | Portrait and name in tables |
| `StreamedTable` | The squad table: sorting, views, many rows |

## Our own assets (none made yet)
| Asset | Source |
|---|---|
| Fonts | Only with an open licence, the licence kept beside the file |
| Icons, textures | Own drawings |
| Club crests, competition logos, faces | Never ours; always from the running game |
