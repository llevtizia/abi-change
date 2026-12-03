# HERO-IG UI Kit · 9-slice sprites for Unity

Reference resolution 1920×1080. `Sprites@1x` matches the design canvas; `Sprites@2x` is for 4K/crisp scaling.

## Quick start
1. Copy the whole `HERO-IG_UI_Kit` folder into `Assets/` (keep the folder name).
2. `Editor/HeroIgSpritePostprocessor.cs` sets import settings and 9-slice borders automatically.
   Already imported before adding the script? Right-click the folder > Reimport.
3. On every Image: **Image Type = Sliced**. With @2x sprites set **Pixels Per Unit Multiplier = 2**.
4. Canvas Scaler: Scale With Screen Size, 1920×1080, Match 0.5.
5. Buttons: Transition = **Sprite Swap** (`_n` normal, `_h` highlighted/selected, `_p` pressed, `_d` disabled).
   On Pressed, move the label 4 px down.
6. Fonts: Fredoka (titles, buttons) + Nunito (body), both OFL, via TextMeshPro Font Asset Creator.

## Borders (px @1x, Sprite Editor order L R T B)
| Sprite | Size | L | R | T | B |
|---|---|---|---|---|---|
| spr_panel.png | 96×102 | 32 | 32 | 32 | 38 |
| spr_ribbon_indigo.png | 128×64 | 56 | 24 | 24 | 24 |
| spr_ribbon_coral.png | 128×64 | 56 | 24 | 24 | 24 |
| spr_btn_primary_n.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_btn_primary_h.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_btn_primary_p.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_btn_primary_d.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_btn_secondary_n.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_btn_secondary_h.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_btn_secondary_p.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_btn_secondary_d.png | 96×70 | 24 | 24 | 24 | 30 |
| spr_slot.png | 80×80 | 20 | 20 | 20 | 20 |
| spr_slot_sel.png | 80×80 | 20 | 20 | 20 | 20 |
| spr_row.png | 64×52 | 16 | 16 | 16 | 16 |
| spr_row_sel.png | 64×52 | 16 | 16 | 16 | 16 |
| spr_pill.png | 120×56 | 28 | 28 | 28 | 28 |
| spr_tag.png | 80×40 | 20 | 20 | 20 | 20 |
| spr_bar_track.png | 64×24 | 12 | 12 | 12 | 12 |
| spr_bar_fill.png | 64×24 | 12 | 12 | 12 | 12 |

## Not sliced
| Sprite | Size | Image Type |
|---|---|---|
| spr_handle.png | 40×43 | Simple (slider handle) |
| spr_btn_close.png | 64×70 | Simple |
| spr_ring.png | 120×120 | Simple, or Filled Radial 360 for cooldown |
| spr_key.png | 56×60 | Simple (letter is a TMP label) |
| spr_pattern.png | 512×512 | Tiled (seamless) |

## Rules when you make new sprites
- All detail in the corners; border ≥ radius + stroke (+ lip on that side).
- Edges: straight strokes and flat fills only. No gradients, diagonals or text along a stretching edge.
- Centre is flat. Patterns go on a separate Tiled image.
- Shadows are solid lips inside the bottom border, never blurred.
- Never rotate inside the sprite; tilt with the RectTransform.
- Even, whole-pixel sizes; element never smaller than L+R by T+B.
- States of one control share size and borders. Recolour with new sprites, not Image.color (tint recolours the navy stroke).
- Bars: drive the fill width with the RectTransform (Slider Fill Rect). Image Type Filled ignores slices.

Palette: Navy #2B4A7B · Coral #EB5B73 · Coral lip #B23A52 · Indigo #5B5BA3 · Mint #83C3B3 · Orange #F39B43 · Cream #F6F4EC · Paper #FFFFFF
