# STYLES.md — 2D Horror Platformer Art Bible
Game: 2D horror platformer (tiny red-hooded wisp, white glowing eyes, black void levels)
Source of truth: your 2 screenshots + `AnimationSheet_Character_Fixed.png`
Use this file with EVERY generation to keep consistency. Copy the STYLE ANCHOR verbatim into each prompt.

## 1. STYLE ANCHOR (paste verbatim into every image prompt)
```
dark moody 2D pixel art, 32x32 tile base, PPU 32, crisp pixels, 1px outlines, limited muted palette, deep blacks and desaturated blue-grey stone, single warm accent light, heavy darkness, isolated sprites on transparent background, no backdrop, no blur, no anti-aliasing, no gradient shading, no photorealism, no 3D render, tileset spritesheet layout with clear grid spacing
```
Engine: pixel-perfect camera, PPU = 32. All tiles 32x32. Generation is 1024x1024 (= 32x32 tiles at 32px). Do NOT upscale with bilinear — Nearest Neighbor only.
Transparency: ALL sheets = transparent background (alpha). In-game void/black comes from your scene background, NOT baked into sprites. Prompts say "transparent background" + negative "black background, white background".

## 2. Palette (sampled from your screenshots)
- Void black: #05060A (background must be this — makes tiles cut out cleanly)
- Stone dark: #1A2230 / #232E42
- Stone edge highlight: #3E4F6B / #6B7E9B (top bevel only, 1-2px)
- Wood brown: #6B3A24 / #8A4E2E (planks + crates)
- Chain grey: #2B3547
- Torch orange: #C96A1E / glow #FF9A3C
- Light-blue lamp glow: #BFD8FF, core #FFFFFF
- Character red: #E81B34 / #FF2038, eyes #FFFFFF
- Bone white: #C9D2D8 (skulls)
- Blood / HP red: #C1121F, dark red shadow #5A0A12
- Light-orb yellow-white: #FFE89A, core #FFFFFF, glow #FFD23C
- Forest addition (must still match darkness): moss #2A3B2E, dead leaf #4A3B28, bark #2E2118

Rule: max ~16 colors per spritesheet. No neon saturation except HP red + light orb + torch glow.

## 3. Lighting / Mood
- 80% black negative space. Tiles lit as if by single torch/lamp.
- Top-edge highlight only. No drop shadows except 1px dark outline.
- Torch/lamp glow is painted as 2-3px soft pixels, NOT a real light bloom (keeps sprites usable).
- Horror feel = emptiness + small details (chains, cobweb, skull, spikes), not gore overload.

## 4. Tile Rules (critical — PPU 32, pixel-perfect camera)
- Base tile 32x32 ONLY. All prompts ask for "even grid, 8px gaps on black".
- Generation 1024 / 32 = 32px per tile. Design so each tile slices clean to 32x32 with no rescaling.
- Castle brick from screenshot 2 = reference: blue-grey bricks, 1px mortar line #10151E, top bevel #6B7E9B, brick courses fit inside 32x32.
- Platform top = lighter strip (walkable readable), sides = dark.
- No diagonal / isometric tiles. Strict side-view platformer.
- Props sized for 32 PPU: crate = 32x32 (1 tile), spikes strip = 32x16 or 32x32, chain/vine = 16px wide x 32/64/96 tall, torch = 16x32, standing lamp = 16-24 wide x 64 tall (2 tiles), skull/pot = ~16-24px inside a 32 cell, doors/arches = 64 tall (2 tiles).
- Pixel-perfect rules: no rotated pixels, no 0.5px lines, outlines 1px at 32px scale, keep silhouettes on whole pixels.

## 5. Character Reference
- Main char: ~28-32px tall (fills ~1 tile at PPU 32), round red hood, black face hole, two white oval eyes, stubby body, no arms visible, 2-frame waddle.
- When generating environments, add: "scale matched to a 32px-tall hooded character at PPU 32, doors 2 tiles (64px) high, platforms 1 tile (32px) thick".
- If your AnimationSheet frames are NOT 32x32, pad them to 32x32 (or 32x48 / multiples of 32) with transparent/black — do not stretch. Keep PPU 32 import, Filter Mode Point, Compression None.
- DO NOT regenerate the character in env sheets (saves credits + avoids drift). Use your existing `AnimationSheet_Character_Fixed.png` as reference image if tool supports it.

## 6. Consistency Workflow (credit-saving)
1. Generate each sheet ONCE at 1024x1024, n=1 (don't do variations).
2. If a tile is wrong, use EDIT with mask on that tile only — never regenerate whole sheet.
3. Keep this seed phrase identical across all 4 sheets: `lone tiny red-hooded wisp scale, desolate horror void`
4. Keep background pure black or transparent — never white, never gradient.
5. Upscale with Nearest Neighbor only (keeps pixels crisp). Never use bilinear — it breaks pixel-perfect camera.

## 8. Unity / Godot PPU-32 setup (do once)
- Import: Filter Mode Point (no filter), Compression None, Mesh Type Full Rect.
- Unity Pixel Perfect Camera: PPU 32, same as sprites. Reference Resolution = your base (e.g. 480x270 x4 upscaled, or 640x360). Upscale Render Texture OFF unless you need it — keep integer scale.
- Godot: stretch mode canvas_items, aspect expand, texture filter Nearest, snap 2D to pixels ON.
- UI pixel style: same palette + 1px outlines at 32-PPU scale, buttons sized in multiples of 8px (e.g. 256x32, 192x32), 9-slice borders so text stays sharp. Use a pixel font in-engine (no baked text in spritesheet).

## 7. Future Castle Rooms (ideas only — DO NOT generate yet)
- Library: tall dark shelves, floating dust, green-shaded desk lamp, ladder, torn books
- Chapel: broken pews, tall candles, stained-glass shard window (dim blue/red)
- Dungeon: cage bars, rusted gate, dripping pipe
- Tower: spiral stair tiles, arrow-slit window, wind-torn banner
All reuse same STONE base + new 2-3 prop tiles each. That's how you keep consistency cheap.
