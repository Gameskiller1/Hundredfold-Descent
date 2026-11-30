# CREDIT SAVER + CONSISTENCY TOOLS

## Save credits (read before generating)
1. n=1 always. Never ask for variations — pick best tile and EDIT it.
2. 1024x1024 for sheets, 1536x1024 for backgrounds only.
3. Generate in order: Castle -> UI -> Forest -> Transition -> Backgrounds.
   Forest + Transition prompts reference castle shapes, so lock castle first.
4. If generation has 1-2 bad tiles: crop around them, inpaint/edit only those. Do NOT regen full sheet.
5. Text in UI: keep buttons empty, add labels in-engine. Regenerating for typos wastes credits.
6. Keep seed phrase identical: `lone tiny red-hooded wisp scale, desolate horror void` — this is your cheap "seed".

## After each generation (5-min checklist, PPU 32)
- [ ] Open at 400% — edges crisp, no AA blur? No bilinear smear?
- [ ] Background transparent? No baked black/white box around tiles? If baked, key it out once, don't regen.
- [ ] 32px grid aligns? Import PPU 32, Filter Point, Compression None.
- [ ] Place red character next to tiles — doors 64px (2 tiles)? Platforms 32px thick, readable?
- [ ] UI: buttons multiples of 8 (e.g. 256x32), icons 32x32 / 16x16, 9-slice 8px borders?
- [ ] Log what worked in GENERATION_LOG.md (palette hexes the model actually used).

## Slicing (PPU 32)
- Sheets are made with gaps on black → Unity Sprite Editor Grid 32x32 (or Godot Atlas 32x32 with separation).
- Do NOT resize to fit 32 — design is already 32px. If sheet comes back off-grid, re-slice manually, never stretch.
- Character sheet: pad frames to multiples of 32 (32x32, 32x64), PPU 32, Point filter.
- Background strip: split into 3 equal parts, set each to ParallaxBackground with 0.2 / 0.5 / 1.0 scroll.

## Palette quick ref
Void #05060A, stone #232E42, bevel #6B7E9B, wood #6B3A24, torch #FF9A3C, lamp #BFD8FF, red #FF2038, bone #C9D2D8, HP #C1121F, orb #FFE89A
Full bible: STYLES.md
Prompts: PROMPTS.md
