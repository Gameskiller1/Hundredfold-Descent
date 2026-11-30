# PROMPT PACK — copy, paste, send back. 4 sheets + 1 bonus background.
How to use: send me back ONE prompt at a time with "generate this". I will generate n=1, 1024x1024 to save credits.
All prompts already include your STYLE ANCHOR. Don't edit them except the [brackets].

Global settings for ALL: size 1024x1024, n=1, background TRANSPARENT, output png. Engine: PPU 32, pixel-perfect camera, Nearest Neighbor only.

---

## PROMPT 1/4 — CASTLE INTERIOR spritesheet (improved + new tiles)
Copy everything between --- lines:

---
dark moody 2D pixel art, 32x32 tile base, PPU 32, crisp pixels, 1px outlines, limited muted palette, deep blacks and desaturated blue-grey stone, single warm accent light, heavy darkness / negative space, isolated on transparent background, no backdrop, no blur, no anti-aliasing, no photorealism, tileset spritesheet layout with clear grid spacing, lone tiny red-hooded wisp scale, desolate horror void,
2D platformer tileset spritesheet, haunted castle interior, desaturated blue-grey brick tiles matching existing game (flat wall brick, platform top with light bevel edge, outer corner, inner corner, pillar column, stairs step), wooden plank bridge with support beam, wooden crate, metal spikes strip, hanging chains (3 lengths), wall torch with small orange flame, tall blue-white standing lamp (like reference), cobweb corner, clay pot, small skull pile, cracked floor detail, each tile 32x32, scaled for 32px-tall character, doors 64px tall, arranged in neat rows on transparent background, even spacing, no character, no text, no UI, pixel-perfect
Negative: black background, white background, gradient background, photorealistic, 3D, blurry, anti-aliased, isometric, text, watermark, character, enemy, 16x16 tiny tiles
---

Covers: upgrades your existing tiles + adds corners/pillar/stairs/cracks you were missing.
Tile count ~18-22. Best first generation.

---

## PROMPT 2/4 — HAUNTED FOREST spritesheet (same style, new biome)
Copy everything between --- lines:

---
dark moody 2D pixel art, 32x32 tile base, PPU 32, crisp pixels, 1px outlines, limited muted palette, deep blacks and desaturated blue-grey stone, single warm accent light, heavy darkness / negative space, isolated on transparent background, no backdrop, no blur, no anti-aliasing, no photorealism, tileset spritesheet layout with clear grid spacing, lone tiny red-hooded wisp scale, desolate horror void,
2D platformer tileset spritesheet, dead haunted forest at night, dark mossy dirt platform tops with grass silhouette edge, dirt fill tile, gnarled bark trunk tile, bare twisted branch platform, thorn spikes variant (recolor of castle spikes but wooden), hanging moss vines (3 lengths, matching castle chain slots), pale mushroom lamp (cold blue glow, matches castle standing lamp), dead bush, fallen log bridge (matches wooden bridge size), crow skull, stone fragment reusing castle palette, each tile 32x32, arranged in neat rows on transparent background, even spacing, no character, no text, pixel-perfect, same scale as 32px-tall hooded character at PPU 32
Negative: black background, white background, gradient, daytime, cartoon cute, saturated green, photorealistic, 3D, blurry, anti-aliased, isometric, text, watermark, 16x16 tiny tiles
---

Why this works: reuses castle shapes (spikes, chains->vines, lamp->mushroom, bridge->log) so forest + castle tile-match. Cheap consistency trick.

---

## PROMPT 3/4 — TRANSITION / GATEWAY spritesheet (castle <-> forest + library teaser)
Copy everything between --- lines:

---
dark moody 2D pixel art, 32x32 tile base, PPU 32, crisp pixels, 1px outlines, limited muted palette, deep blacks and desaturated blue-grey stone, single warm accent light, heavy darkness / negative space, isolated on transparent background, no backdrop, no blur, no anti-aliasing, no photorealism, tileset spritesheet layout with clear grid spacing, lone tiny red-hooded wisp scale, desolate horror void,
2D platformer transition tileset spritesheet, overgrown castle courtyard gateway between castle and forest: half-brick half-moss blend tiles (2-3 transition edge tiles), broken castle wall with roots growing through, mossy bricks, ivy-covered arch door frame (2 tiles / 64px high for player), stone steps with leaves, iron gate fragment, courtyard lamp post (mix of castle lamp + forest mushroom), bookshelf fragment + scattered torn books (library teaser, dark wood matching crate palette), dead tree growing from rubble, each tile 32x32, arranged in neat rows on transparent background, even spacing, no character, no text, pixel-perfect
Negative: black background, white background, gradient, photorealistic, 3D, blurry, anti-aliased, isometric, text, full rooms, character, 16x16 tiny tiles
---

Covers: lets you build transfer zone + tests library wood color before we commit to full library later.

---

## PROMPT 4/4 — UI spritesheet (menu + bars + icons)
Copy everything between --- lines:

---
dark moody pixel-art game UI, PPU 32, chunky crisp pixels, 1px outlines, limited muted palette, deep blacks, single warm accent light, isolated on transparent background, no backdrop, no blur, no anti-aliasing, no photorealism, UI spritesheet layout with even spacing, desolate horror void,
2D horror game UI spritesheet, flat pixel icons, no perspective, pixel-perfect for pixel-perfect camera: main menu button frames (5 empty ornate dark-stone buttons with thin silver bevel, same size e.g. 256x32px, 9-slice friendly with 8px corners, no text, for Continue / New Game / Load / Settings / Quit), small menu decorations (tiny skull, candle, chain link, cobweb corner, thorn divider, all on 32px grid), HP bar (long thin dark frame ~256x16 with empty red fill segment, gothic), Light bar (same frame style but thin ~256x12, empty pale yellow-white fill segment), HP icon 32x32 (small bleeding red heart / hooded drop, red #C1121F), Light orb icon 32x32 (small glowing star-orb, pale yellow-white #FFE89A with white core), coin of light pickup 16x16 (small star shard), arranged in neat grid on transparent background, no text letters, no character, sharp pixels
Negative: black background, white background, gradient background, photorealistic, 3D glossy mobile UI, blurry, anti-aliased, smooth vector UI, text, letters, words, watermark, character sprite
---

Notes:
- Buttons are EMPTY + 9-slice friendly on purpose — you add text in-engine with a pixel font (TextMeshPro / Label with integer scaling) so it stays crisp + localizable. Saves regenerations.
- UI is pixel-style too: import at PPU 32, Filter Point, 9-slice buttons (8px borders), sizes multiples of 8 (256x32 buttons, 256x16 bars, 32x32 icons).
- Generate this one with transparent background (same as all sheets — required).
- Your void/black comes from the scene behind, not the sprite.
- HP = red, Light = yellow-white as you asked.
- Your "3D character under light in main menu" is done in-engine (spotlight + model), not in this sheet — don't waste a generation on it.

---

## BONUS PROMPT 5 — 3x PARALLAX BACKGROUNDS (generate LAST, 1 credit for all 3)
Copy everything between --- lines:

---
dark moody 2D pixel art, no blur, no photorealism, desolate horror void, wide 1536x1024 side-view parallax background strip, three panels side by side separated by black: 1) black castle interior void with faint distant brick arches and tiny torch dots, 2) dead forest silhouette with bare twisted trees and pale moon haze, 3) overgrown courtyard gateway with arch ruin between stone and trees, very dark, 80% black negative space, faint desaturated blue-grey silhouettes only, no foreground tiles, no character, no text, no UI, flat colors
Negative: detailed foreground, bright sky, daytime, character, tileset grid, text, watermark, photorealistic, 3D
---

Use size 1536x1024 for this one only. Slice into 3 in-engine for parallax. Optional layers — single image works fine.

---

## WHAT TO SEND BACK TO ME
Reply with e.g.:
`generate 1` or paste PROMPT 1 back.
I will then generate: n=1, 1024x1024 (1536x1024 for #5), 1 credit each.
Order to save credits: 1 -> 4 -> 2 -> 3 -> 5. Castle + UI give you the most immediate value; forest/transition depend on castle palette locking in.

Future castle rooms (NOT prompting yet, ideas for later): Library (shelves + green desk lamp + ladder), Chapel (pews + candles + shard window), Dungeon (bars + rust gate), Tower (spiral stair + banner). Each = 1 small edit/add-on sheet reusing STONE base.
