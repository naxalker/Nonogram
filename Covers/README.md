# Covers

Two concepts for A/B tests:

- **A**: the moment of reveal. A puzzle that is almost solved turns into a colored fox.
- **B**: the collection. A wall of solved and unsolved pictures sits behind a title made of colored tiles.

Each concept has `en`, `ru` and `notext` variants.

- `Source/` holds layered SVGs (groups: Background, Decorations, Wall, Board, Clues, Cells, Cursor, Title). Open them in Figma (drag and drop) or Illustrator. Text stays editable. It uses Nunito Bold, which is in `Fonts/`; install it for Illustrator.
- `Export/` holds ready-to-upload PNGs.

## Regenerating

```
python tools/make_covers.py   # Source/*.svg from the level sprites in Assets/Nonogram/Visuals/Level Patterns
python tools/export_png.py    # Export/*.png via headless Chrome
```

## Which file goes where

| Platform | Asset | File |
|---|---|---|
| Yandex Games | Cover 800×470 | `cover_800x470.png` |
| Yandex Games | Icon 512×512 | `icon_512x512.png` |
| Yandex Games | Hero image 1560×520 (optional) | `hero_1560x520.png` |
| CrazyGames | Landscape 1920×1080 | `landscape_1920x1080.png` |
| CrazyGames | Portrait 800×1200 | `portrait_800x1200.png` |
| CrazyGames | Square 800×800 | `square_800x800.png` |
| Playgama, GamePix, GameDistribution, Y8, GameMonetize | Sizes are set by each upload form | the closest of: `landscape_1920x1080` / `landscape_1280x720`, `square_800x800` / `square_512x512`, `classic_512x384` (4:3) |

CrazyGames allows no text on covers except the game title. Use `en` or `notext` there.

On Yandex the A/B test of covers is run from the developer console. Upload A and B as two cover variants for the same language.
