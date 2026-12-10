# Liminal PSX Office Kit 2.0

PS1-style office level pieces for empty offices and endless corridors, for liminal, backrooms-style and analog horror games, with a floor builder for Godot 4. By Cordatix.

- **69 pieces, 194 ready models** (1.1's 43 pieces in 86 models, their aged finishes, and 2.0's lift, glass partitions, restroom, meeting room, glass entrance and decay), 2-770 triangles each
- Snap on a 2 m grid: rooms are 3 m tall, one storey is 4 m
- Godot 4: a floor builder (`CordatixOfficeFloor`), an endless corridor (`CordatixEndlessOffice`), a working lift, doors that open away from the player, one GridMap library, a scene per model, 2.0's demo and 1.1's demo level
- Formats: Godot 4 project, GLB, OBJ + MTL, FBX (Unity, Unreal) and a Blender asset library
- 119 textures and 8 emission maps (the glow of the lit pieces), 64 px per metre, nearest filtering, all included

## Downloads

Every zip unzips into the same folder, `Cordatix_LiminalPSXOfficeKit_v2.0/`, with this README, LICENSE.txt and Catalog.csv. Take the ones you need.

| Zip | What it holds |
|---|---|
| `Cordatix_LiminalPSXOfficeKit_v2.0.zip` | start here: the Godot 4.3+ project (a scene per model, the floor builder and its presets, the endless corridor, the lift, the doors, one GridMap library, 2.0's demo and 1.1's demo level) |
| `Cordatix_LiminalPSXOfficeKit_v2.0_GLB.zip` | GLB, every model, its textures embedded |
| `Cordatix_LiminalPSXOfficeKit_v2.0_OBJ.zip` | OBJ + MTL with their textures, every model; the overview sheets of every model |
| `Cordatix_LiminalPSXOfficeKit_v2.0_FBX.zip` | FBX for Unity and Unreal, every model, with its textures |
| `Cordatix_LiminalPSXOfficeKit_v2.0_Blender.zip` | the Blender asset library: every model with its preview |

## Folders

| Folder | What it is |
|---|---|
| `Godot/` | Godot 4.3+ project: open `project.godot` and press Play for 2.0's demo, or copy the `cordatix` folder into your project |
| `GLB/` | One .glb per model, textures embedded, nearest filtering |
| `FBX/` | One .fbx per model (metres, +Y up) and `FBX/textures/` |
| `OBJ/` | One .obj + .mtl per model and `OBJ/textures/` |
| `Blender/` | `Cordatix_LiminalPSXOfficeKit.blend`: every model marked as an asset, one collection per category (Blender 5.2) |
| `Overview/` | Sheets of every model with its file name |
| `Catalog.csv` | Every piece: size, triangles, models, textures, description |

## Aged walls, or classic

2.0 adds three aged finishes (`mustard_aged`, `cream_aged`, `mint_aged`): new files and new models (`wall__mustard_aged` and so on) beside 1.1's four. The floor builder, the endless corridor and 2.0's demo use the aged ones unless you set their `look` to `classic`. 1.1's models, its ready scenes, its GridMap items and its demo level keep their classic finishes: a level you built with 1.1 looks as it did.

## Grid and pivots

- Units are metres. +Y is up and -Z is north.
- Every piece's origin is the **floor centre of its 2 x 2 m cell**.
- Walls and other edge pieces sit on the cell's **north edge, inside the cell** (z from -1.0 to -0.9). Rotate the piece 90 degrees about its origin to put it on another edge.
- Two rooms back to back each place their own wall, which gives a 0.2 m wall with a different finish on each side.
- Straight walls have open ends so they can line up without z-fighting. Close free ends with `wall_end_left` / `wall_end_right`, and fill outer corners with `corner_outer`.
- Multi-cell pieces (`stairs`, `stair_railing`: 1 x 3 cells) are centred on their middle cell.
- **Stairs:** at rotation 0 the flight climbs north (-Z): the bottom step is at the cell edge z = +3, the top meets the next storey's floor (y = 4) at z = -3. It is 1.8 m wide, so it fits between the walls of a 1-cell stairwell; leave the upper-floor cells above the run empty and close the 3-4 m gap with `slab_edge`. `stair_railing` hangs on its west side. One straight flight is included (no landing or turn piece yet). Its collision is a 35-degree ramp under the nosings, so any CharacterBody3D walks up without step-climbing code.
- **Collision:** walls, floors, ceilings, doors, columns, cubicles, stairs and railings collide; lights, signs and the crown trim are visual only. Floor and ceiling collision is the surface itself, with no thickness; for fast projectiles, give your floors a thicker collision box.
- Ceilings sit at 3 m. The next storey's floor is at 4 m; `slab_edge` closes the 3-4 m gap around a stairwell.
- 2.0's room pieces stand on the same grid: the restroom's tiled walls and the glass partitions sit on the cell's north edge like the walls; the stalls, urinals, counter, mirror and dryer stand against that edge; the lift wall's opening takes `lift_doors` at the same place and rotation, and `lift_car` stands in the next cell (the shaft) with its open side towards the doors.

## Godot 4

1. Copy `Godot/cordatix/` into your project (keep the folder name). Textures and materials are in `cordatix/liminal_psx_textures/`, exactly as in *Liminal PSX Textures*, so owning both packs never duplicates a file. `cordatix/shared/` holds the series' PSX shaders and scripts, the newest ones (the same as in the Haunted PSX packs): if you also own *Liminal PSX Textures* or *Liminal PSX Office Props*, keep this pack's copy when you copy both (opaque materials no longer shade themselves under shadow-casting lights in the PSX look, and glass stays see-through); it draws their materials the same. *Liminal PSX Office Props* also carries this kit's free sampler pieces and its two scripts, as Office Kit 1.0 made them: keep this pack's copy of `cordatix/liminal_psx_office_kit/` too (copy this pack after Office Props).
2. **GridMap:** add a GridMap, set its Mesh Library to `res://cordatix/liminal_psx_office_kit/liminal_psx_office_kit.meshlib.tres`, Cell Size to (2, 4, 2) and turn **Cell > Center Y off**. A GridMap cell holds one item, so use one GridMap for floors, one for ceilings and one per wall direction (the demo level `demo/office_level.tscn` shows this). In the editor, rotate a piece with the GridMap rotation keys (S rotates around Y). From code:

   ```gdscript
   var id := grid.mesh_library.find_item_by_name("wall")
   var basis := Basis(Vector3.UP, deg_to_rad(90.0))   # 0 north edge, 90 west, 180 south, 270 east
   grid.set_cell_item(Vector3i(x, 0, z), id, grid.get_orthogonal_index_from_basis(basis))
   ```

   Orthogonal indices for those rotations: 0 deg = 0, 90 deg = 16, 180 deg = 10, 270 deg = 22.
3. **Lights:** attach `res://cordatix/liminal_psx_office_kit/scripts/gridmap_lights.gd` to every GridMap that holds lamps or signs (the demo has one per layer) and it adds a light for every glowing piece when the scene starts: a downward SpotLight3D for ceiling lights, tubes and fixtures, a small OmniLight3D for exit signs.
4. **Scenes:** `res://cordatix/liminal_psx_office_kit/pieces/` has a ready scene per variant: a StaticBody3D with mesh and collision for solid pieces, a plain Node3D with the mesh for lights, signs and trim (their lights included). Door scenes are a Node3D whose `Hinge` is an AnimatableBody3D swung by `scripts/door.gd`, so the leaf's collision swings with it. Place a door at the centre of its doorway's cell with the same Y rotation as the doorway piece (`door_glass_left` / `door_glass_right` go in `wall_doorway_double`, the others in `wall_doorway`). Doors open when a node in group `player` comes within `open_distance` (2.5 m from the middle of the door's cell; a player on the other side of the doorway is measured as if mirrored through it, so a door opens about 3.4 m before its doorway from both sides; the demo player adds itself with `add_to_group("player")`) and swing open in 0.4 s, away from the player: the leaf swings to the far side of the doorway from whichever side the player comes (`open_away`, on by default; turn it off for a door that always opens to `open_degrees`, the side the door scene faces). If the player turns back while a door closes, its leaf swings back through the frame to their far side, unless it is still more than 60 degrees open: then it opens fully again on their side, out of their way before they reach it. Keep both sides of a doorway clear for the leaf's 1 m swing. This is tested from both sides and turning back as a door closes, with `open_away` on and off, at the demo's walk and run speeds (3 and 6 m/s); with `open_away` on, the leaf never swings into the runner (one hugging the hinge-side jamb can still brush the open leaf, as at any door). A faster runner can be held up, bumped aside or pinned by the swinging leaf, so for a faster controller raise `open_distance` (3 m is tested up to 8 m/s, 4.5 m up to 12 m/s). With `auto_open` on (the default) a door follows the player's distance every physics frame: `toggle()` does nothing, and a door with `start_open` swings shut unless a player is near. For a door your own code controls (an interact key, a switch, a cutscene), set `auto_open = false`: then `toggle()` opens and closes it (away from the nearest node in group `player`) and `start_open` sets how it starts.
5. **PSX look:** `cordatix/shared/shaders/psx_materials.gd` turns any material into the PSX shader (`PSX.to_psx(mat)`); the demo toggles it with P. Floors, ceilings, walls, baseboards, columns, cubicle panels, stairs and the elevator doors are cut into 0.5 m quads, so the affine texture warping keeps tile lines and edges straight; on large single quads of your own use a lower affine strength: `PSX.to_psx(mat, 240.0, 0.25)`.
6. **Many lamps:** the Compatibility renderer draws 32 lights at a time (8 per mesh) by default, so lamps drop in and out as you walk. The demo raises Rendering > Limits > OpenGL > Max Renderable Lights to 64 and Max Lights Per Object to 32 (Godot 4.3 needs 32 so that walls lit by many lamps get the light they get in newer versions); do the same in your project (turn on Advanced Settings in Project Settings to see them; Godot asks for a restart).

1.1's demo level (`demo/showcase.tscn`) controls: WASD move, mouse look, Shift run, P PSX look on/off, number keys jump to a spot, G gallery of every piece, H help, Esc free the mouse.

7. **The floor builder:** add a Node3D, attach `res://cordatix/liminal_psx_office_kit/scripts/office_floor.gd` (class `CordatixOfficeFloor`) and set its numbers in the Inspector: `preset` (`lift_lobby_floor`, `open_office`, `abandoned_floor`) or `length` (3-24 cells of 2 m), `north` and `south` (the rooms west to east as `"type:width"`: office, open, meeting, restroom, break, reception, copy, lobby, lift, stairs), `depth` (2-5), `storeys` (1-3), `west` and `east` (window, wall, door, open), `look` (aged, classic), `decay` and `lit` (0-1) and `seed`. It builds itself when the scene starts; in the editor, tick `build_now` and its pieces save with your scene (make them local to edit one by hand). Building again frees every child of the floor node first, your own nodes too: keep yours beside the floor node, not under it. Its doors open for a node in group `player`, as in step 4. The same numbers always build the same floor. From code: `floor.build({"preset": "open_office", "seed": 7})`. With *Liminal PSX Office Props* in the project (`res://cordatix/liminal_psx_office_props/`) and `furnish` on, the builder also furnishes the rooms with its desks, chairs and the rest.
8. **The endless corridor:** a Node3D with `res://cordatix/liminal_psx_office_kit/scripts/office_endless.gd` (class `CordatixEndlessOffice`) builds one-storey segments ahead of the camera along +X and -X and frees the ones behind; each segment's rooms come from `seed` and its number, so walking back you find the rooms you passed. `loop_after` > 0 brings the corridor round to its first segment after that many.
9. **The lift:** the builder puts the lift's wall, doors and a call panel on every storey and the car on the ground storey; `scripts/office_lift.gd` runs it. A node that calls `interact(player)` on a call panel (the demo's E key does) brings the car; its doors slide open and shut again after `open_seconds`; the panel in the car takes it on to the next storey (to send it to a storey of your choice, call `call_to(k)` on the lift node, `k` from 0 at the ground). `lift_car`'s origin is its floor's centre, 4 cm below the cell's floor, where its own floor's thickness sits. Lamps: the builder keeps the `light_budget` lamps nearest the camera on (the Compatibility renderer drops lamps over its limit).
10. **2.0's demo** (`demo/office_demo.tscn`, the main scene): WASD move, mouse look, Shift run, E use (a lift's call panel, the car's panel), 1 open office, 2 lift lobby, 3 abandoned floor, 4 the endless corridor, R the same floor with a new seed, C classic or aged walls, P PSX look, H help, Esc free the mouse.
11. **GridMap ids:** the library keeps 1.1's 86 items at their 1.1 numbers; 2.0's models come after them, so a GridMap made with 1.1 opens unchanged. *Liminal PSX Office Props* 1.0 carries 1.0's copies of this kit's eight free pieces and its door and lights scripts (no GridMap library): copy this pack after Office Props, so this pack's newer files win (step 1).
12. **1.1's demo level** (`demo/showcase.tscn`): its gallery (G) lists every model in `data/pieces.json`, so it now shows 2.0's pieces and aged finishes too; the level itself is 1.1's.
13. **Details:** `door_wood_numbered`'s number is part of its texture, the same on every door; `sink_counter` is wall-mounted, open at the back, and stands against a wall (the builder puts it there).

## Unity

1. Copy `FBX/` (with `FBX/textures/`) into `Assets/`.
2. Model import: Scale Factor 1, Convert Units on. The pieces come in at 1 unit = 1 m with no rotation.
3. Materials: Extract Materials, assign the matching PNG from `textures/` if Unity did not find it.
4. Textures: Filter Mode **Point (no filter)**, Compression **None**, Generate Mip Maps **on** (opaque) / off (cut-outs), Wrap Mode **Repeat**.
5. Snapping: set the grid snap to 2 and rotate in 90 degree steps.

## Unreal Engine

1. Import the FBX files (Import Uniform Scale 1, Convert Scene Unit on): 1 m becomes 100 units.
2. Textures: Filter **Nearest**, Texture Group **2D Pixels (unfiltered)**, Compression **UserInterface2D (RGBA)** for exact colours, Mip Gen Settings **NoMipmaps** only on the cut-out textures.
3. Snapping: grid 200, rotation 90.

## Blender

Add the `Blender/` folder as an asset library (Preferences > File Paths > Asset Libraries) and drag pieces in, or open `Cordatix_LiminalPSXOfficeKit.blend`.

## Pieces

| Piece | Group | Size (m) | Tris | Models | Description |
|---|---|---|---|---|---|
| `wall` | Walls | 2.000 x 3.000 x 0.115 | 120 | 7 | Straight 2 m wall, 3 m tall, 0.1 m thick, with a vinyl baseboard |
| `wall_doorway` | Walls | 2.000 x 3.000 x 0.115 | 104 | 7 | 2 m wall with a 1 x 2 m doorway and painted jambs |
| `wall_doorway_double` | Walls | 2.000 x 3.000 x 0.115 | 128 | 7 | 2 m wall with a centred 1.8 x 2.0 m double doorway, painted jambs and 0.1 m wall stubs (door_glass_left/right hang in it) |
| `wall_end_left` | Walls | 2.000 x 3.000 x 0.115 | 140 | 7 | 2 m wall, 3 m tall, whose free end at the left (-x) is closed with a cap and a baseboard return |
| `wall_end_right` | Walls | 2.000 x 3.000 x 0.115 | 140 | 7 | 2 m wall, 3 m tall, whose free end at the right (+x) is closed with a cap and a baseboard return |
| `wall_low` | Walls | 2.000 x 1.100 x 0.115 | 128 | 7 | 2 m long, 1.1 m high half wall (counter or parapet) with a brushed-steel top cap and a baseboard on both sides |
| `wall_vent` | Walls | 2.000 x 3.000 x 0.120 | 130 | 7 | 2 m wall with a 0.5 m square louvred air vent mounted 2.5 m up, 2 cm proud of the wall |
| `corner_outer` | Outer corner post | 0.115 x 3.000 x 0.115 | 64 | 7 | 0.1 x 0.1 x 3 m corner post that closes an outer corner where two walls from neighbouring cells meet, with baseboard on its two room-facing sides |
| `ceiling` | Ceilings | 2.000 x 0.000 x 2.000 | 32 | 1 | 2 x 2 m drop ceiling at 3 m |
| `ceiling_light` | Ceilings | 2.000 x 0.000 x 2.000 | 50 | 1 | 2 x 2 m drop ceiling at 3 m with a lit fluorescent panel |
| `ceiling_light_off` | Ceilings | 2.000 x 0.000 x 2.000 | 50 | 1 | 2 x 2 m drop ceiling at 3 m with a dead, dark fluorescent panel |
| `ceiling_missing` | Ceilings | 2.000 x 0.320 x 2.000 | 80 | 1 | 2 x 2 m drop ceiling at 3 m with three 0.5 m tiles missing, opening onto a 0.3 m deep plenum with duct and cables |
| `ceiling_stained` | Ceilings | 2.000 x 0.000 x 2.000 | 32 | 1 | 2 x 2 m drop ceiling at 3 m with water-stained tiles |
| `ceiling_tube` | Ceilings | 2.000 x 0.053 x 2.000 | 44 | 1 | 2 x 2 m drop ceiling at 3 m with a surface-mounted bare 1 m fluorescent tube in a 1.1 m steel channel |
| `ceiling_vent` | Ceilings | 2.000 x 0.004 x 2.000 | 34 | 1 | 2 x 2 m drop ceiling at 3 m with a 0.5 m square louvred air vent set into one tile, 4 mm below the plane |
| `floor` | Floor | 2.000 x 0.000 x 2.000 | 32 | 5 | 2 x 2 m floor tile at floor level |
| `door_wood` | Doors | 0.980 x 1.990 x 0.040 | 12 | 1 | Office door leaf, 0.98 x 1.99 x 0.04 m, wood with a lever handle and kick plate; hangs in a wall_doorway, hinged on the left; swings open away from the player (into the room with open_away off) |
| `door_wood_numbered` | Doors | 0.980 x 1.990 x 0.040 | 12 | 1 | Office door leaf, 0.98 x 1.99 x 0.04 m, wood with a brass room-number plate; hangs in a wall_doorway, hinged on the left; swings open away from the player (into the room with open_away off) |
| `door_fire` | Doors | 0.980 x 1.990 x 0.040 | 12 | 1 | Grey steel fire door leaf, 0.98 x 1.99 x 0.04 m, with a wired-glass window and push bar; hangs in a wall_doorway, hinged on the left; swings open away from the player (into the room with open_away off) |
| `door_glass_left` | Doors | 0.894 x 1.990 x 0.030 | 12 | 1 | Left leaf of a dark glass double door, 0.89 x 1.99 x 0.03 m, steel edges; fills the left half of wall_doorway_double, hinged on the far left; swings open away from the player (into the room with open_away off) |
| `door_glass_right` | Doors | 0.894 x 1.990 x 0.030 | 12 | 1 | Right leaf of a dark glass double door, 0.89 x 1.99 x 0.03 m, steel edges; fills the right half of wall_doorway_double, hinged on the far right; swings open away from the player (into the room with open_away off) |
| `door_wood_ajar` | Doors | 0.826 x 1.990 x 0.595 | 12 | 1 | Wooden office door leaf, 0.98 x 1.99 x 0.04 m, left standing open about 35 degrees into the room, static set dressing for a wall_doorway |
| `wall_elevator` | Doors | 2.000 x 3.000 x 0.130 | 218 | 7 | 2 m wall with a recessed 1.2 x 2.1 m elevator: 2 cm steel casing, two closed steel sliding doors set back 5 cm and a call-button plate at 1.1 m (fixed, not animated) |
| `wall_window_night` | Windows | 2.000 x 3.000 x 0.140 | 172 | 7 | 2 m wall with a 1.6 x 1.6 m window (sill at 0.9 m) onto a night cityscape, painted reveals and sill |
| `wall_window_interior` | Windows | 2.000 x 3.000 x 0.220 | 174 | 7 | 2 m wall with an open 1.2 x 1.0 m pass-through window (sill at 1.0 m), painted reveals and a steel sill shelf; no glass |
| `stairs` | Stairs and railings | 2.000 x 4.000 x 6.000 | 506 | 1 | Straight concrete stair, 1.8 m wide (fits between the walls of a 1-cell stairwell; the top tread runs on to 2 m, under those walls, to meet the upper floor), rising 4 m north over 6 m in 16 risers of 0.25 m with 0.375 m linoleum treads and a closed sloped soffit; walkable ramp collision |
| `stair_railing` | Stairs and railings | 0.070 x 4.842 x 5.825 | 308 | 1 | Handrail for the stairs on the west side: 0.9 m above the nosings, mid rail at 0.45 m and posts every 1.5 m, painted green steel; sits just inside a west wall |
| `railing` | Stairs and railings | 2.000 x 1.000 x 0.060 | 108 | 1 | Straight 2 m guard railing, 1 m tall, on the north edge: end posts, top rail and mid rail in painted green steel |
| `slab_edge` | Stairs and railings | 2.000 x 1.000 x 0.100 | 36 | 1 | Concrete slab edge, 2 m wide and 1 m tall (y 3 to 4), closing the gap between ceiling and upper floor along a north edge, with 0.1 m top and bottom returns |
| `column_square` | Columns | 0.530 x 3.000 x 0.530 | 80 | 7 | Square 0.5 x 0.5 m column, 3 m tall, wall finish with a vinyl baseboard on all four sides |
| `column_round` | Columns | 0.603 x 3.000 x 0.603 | 96 | 7 | Octagonal plastered column, 0.6 m across the flats and 3 m tall, in the four wall finishes |
| `column_hazard` | Columns | 0.600 x 3.000 x 0.600 | 48 | 1 | Parking-style 0.6 x 0.6 m concrete pillar, 3 m tall, with a yellow-black hazard band on the lowest 0.5 m of all four faces |
| `cubicle_wall` | Cubicle partitions | 2.000 x 1.500 x 0.035 | 104 | 1 | 2 m long, 1.5 m tall office partition panel (3.5 cm thick): grey fabric both sides, steel cap rail and kick strip |
| `cubicle_wall_blue` | Cubicle partitions | 2.000 x 1.500 x 0.035 | 104 | 1 | 2 m long, 1.5 m tall office partition panel with blue fabric on both sides, steel cap rail and kick strip |
| `cubicle_wall_end` | Cubicle partitions | 2.000 x 1.520 x 0.080 | 130 | 1 | 2 m long, 1.5 m tall grey fabric partition panel with a 8 x 8 cm steel end post (1.52 m) at the +x free end |
| `cubicle_wall_low` | Cubicle partitions | 2.000 x 1.100 x 0.035 | 88 | 1 | 2 m long, 1.1 m tall grey fabric partition panel (3.5 cm thick) with steel cap rail and kick strip |
| `cubicle_post` | Cubicle partitions | 0.080 x 1.520 x 0.080 | 26 | 1 | 8 x 8 cm steel joint post, 1.52 m tall, in the cell's north-west corner for L and T partition junctions |
| `light_pendant` | Lights, signs and trim | 1.000 x 0.449 x 0.500 | 28 | 1 | Pendant fluorescent troffer, 1 x 0.5 x 0.08 m, hung on two steel rods from the ceiling; lens at 2.55 m, glowing |
| `light_panel_surface` | Lights, signs and trim | 0.500 x 0.060 x 1.000 | 10 | 1 | Surface-mounted fluorescent panel, 0.5 x 1 x 0.06 m, flush to the ceiling at 3 m, glowing prismatic lens |
| `sign_exit` | Lights, signs and trim | 0.500 x 0.250 x 0.080 | 10 | 1 | Wall-mounted green exit sign, 0.5 x 0.25 x 0.08 m, glowing; sits above a doorway (bottom at 2.15 m) |
| `sign_exit_red` | Lights, signs and trim | 0.500 x 0.250 x 0.080 | 10 | 1 | Wall-mounted red exit sign, 0.5 x 0.25 x 0.08 m, glowing; sits above a doorway (bottom at 2.15 m) |
| `sign_staff_only` | Lights, signs and trim | 0.500 x 0.250 x 0.010 | 10 | 1 | Brushed aluminium STAFF ONLY plaque, 0.5 x 0.25 m and 1 cm thick, centred 1.6 m above the floor on a wall |
| `trim_crown` | Lights, signs and trim | 2.000 x 0.120 x 0.120 | 2 | 1 | 2 m crown moulding on a 45 degree angle between wall and ceiling, 12 cm projection, painted white strip |
| `wall_lift` | Working lift | 2.000 x 3.000 x 0.130 | 148 | 7 | Lift wall, 2 m wide and 3 m tall, on the north edge of the cell: a wall in the room's finish with a lift opening 1.0 x 2.1 m in a brushed steel surround, a grooved sill plate and a dark arrow lantern above; the jambs and soffit lined in steel. Takes lift_doors in its opening |
| `lift_doors` | Working lift | 1.000 x 2.076 x 0.048 | 354 | 4 | Lift doors for a wall_lift's opening: two brushed steel leaves 0.52 x 2.08 m that slide into the wall (parts DoorLeft and DoorRight) |
| `lift_panel` | Working lift | 0.120 x 0.300 x 0.032 | 54 | 2 | Lift call panel, a steel plate 0.12 x 0.30 m and 2 cm deep with two round buttons, up and down, with arrow pictograms; its back on the wall, plate baked at y 1.05 to 1.35, the down arrow glows amber (a weak light). |
| `lift_car` | Working lift | 1.660 x 2.560 x 1.630 | 770 | 2 | Lift car, standing in a shaft cell: 1.6 x 1.6 m inside and 2.4 m tall, brushed steel walls, a dark rubber floor, a handrail on three sides, a backlit ceiling panel and a control panel (1, 2, 3, an alarm bell, a grille) on the right wall; open to +Z with its front edge at z +0.95, dark steel outside, lit by its ceiling panel. |
| `glass_wall` | Glass partitions | 2.000 x 3.000 x 0.100 | 400 | 4 | Glazed office partition, 2 m wide and 3 m tall, on the north edge of the cell: a satin aluminium frame (kick rail, head, 5 cm mullions, a transom) with four glass panes. Two partitions side by side meet at a 5 cm mullion; it meets 1.1's walls vertex to vertex |
| `glass_wall_doorway` | Glass partitions | 2.000 x 3.000 x 0.100 | 360 | 3 | Glazed office partition with a door opening, 2 m wide and 3 m tall: the opening is 1.0 x 2.0 m exactly as 1.1's wall_doorway (aluminium jambs and head), glass beside and above. Takes 1.1's door_wood and door_glass_single |
| `door_glass_single` | Glass partitions | 0.980 x 1.990 x 0.100 | 188 | 2 | Glass office door leaf, 0.98 x 1.99 x 0.04 m: aluminium stiles and rails around a clear glass panel, a vertical pull handle on each face; hangs in a glass_wall_doorway or 1.1's wall_doorway, hinged on the left; swings open away from the player (into the room with open_away off) |
| `glass_post` | Glass partitions | 0.100 x 3.000 x 0.100 | 82 | 1 | Aluminium post, 0.1 x 0.1 x 3 m, at the cell's north-west corner (x -1.0 .. -0.9, z -1.0 .. -0.9) with collars at foot, middle and head, as 1.1's corner_outer: closes a partition's end or an outer corner of a glass room |
| `glass_screen` | Glass partitions | 2.000 x 1.000 x 0.050 | 80 | 2 | Frameless-topped glass screen, 2 m long and 1.0 m tall, to stand on 1.1's wall_low (top at y 1.12): the glass from y 1.12 to 2.12 centred in the band, in an aluminium shoe with clips |
| `wall_tiled` | Restroom | 2.000 x 3.000 x 0.115 | 144 | 4 | Tiled restroom wall, 2 m wide and 3 m tall, on the north edge of the cell: both faces in the bathroom tile (white, dirty white, mint or grimy subway), on the room face a dark green base course 25 cm tall and a narrow dark border course at 1.25 m; meets the kit's walls vertex to vertex |
| `wall_tiled_doorway` | Restroom | 2.000 x 3.000 x 0.115 | 120 | 4 | Tiled restroom wall with a 1 x 2 m doorway (exactly the kit's wall_doorway: door_wood hangs in it), both faces in the bathroom tile, painted jambs, a dark green base course and a narrow border course at 1.25 m on the room face |
| `floor_tiled` | Restroom | 2.000 x 0.000 x 2.000 | 32 | 4 | Tiled restroom floor, 2 x 2 m at floor level in 0.5 m quads: white, dirty white or mint 25 cm tiles, or large grey porcelain |
| `restroom_stall` | Restroom | 1.018 x 1.950 x 1.505 | 452 | 2 | One toilet stall's partitions in painted steel: two 3 cm side panels 1.8 m tall and a front of two pilasters with a 0.62 m door opening, standing 15 cm off the floor on chrome feet, a hinge plate and a bolt keeper. Origin: the middle of the stall's back edge on the floor; the stall extends 1.5 m to +Z and is 1.0 m wide (x -0.5 .. 0.5), its back to the wall. Takes door_stall in its opening |
| `door_stall` | Restroom | 0.629 x 1.930 x 0.064 | 130 | 2 | Stall door leaf, 0.6 x 1.76 m painted steel with a top hinge strap, a floor pivot pin, an inside slide bolt and an occupancy slot; fills the opening of restroom_stall, hinged on its left (-x) edge, swings INTO the stall. Origin as restroom_stall's: the middle of the stall's back edge on the floor (the leaf is at z 1.47) |
| `toilet` | Restroom | 0.420 x 0.830 x 0.646 | 486 | 2 | Restroom toilet, 0.42 wide and 0.64 deep: a white porcelain bowl and trunk, a seat and lid, a low cistern with a chrome flush lever; standing on the floor with its back flush with a wall (origin: the centre of its footprint's back edge on the floor, z = 0 the cistern's back, the bowl towards +Z), seat and lid down. |
| `urinal` | Restroom | 0.370 x 0.940 x 0.330 | 272 | 2 | Restroom urinal, wall-hung: a white porcelain shell 0.37 wide and 0.33 deep with a dished bowl, its lip at 0.60 m and its top at 1.22 m, a chrome flush pipe up to 1.52 m into the wall; back on the wall plane z = 0, clean glaze. |
| `sink_counter` | Restroom | 1.800 x 0.976 x 0.572 | 370 | 2 | Restroom vanity counter, 1.8 m wide and 0.57 deep with its top at 0.85 m: pale stone-effect laminate, two inset basins with chrome taps, a cabinet with three doors and a recessed kick panel; back on the wall plane z = 0, x -0.9 .. 0.9, clean. |
| `restroom_mirror` | Restroom | 1.600 x 0.800 x 0.030 | 79 | 2 | Restroom mirror, 1.6 x 0.8 m with its bottom at 1.0 m: a dull grey-blue glass (it does not reflect) in a thin aluminium frame 0.03 m deep; back on the wall plane z = 0, x -0.8 .. 0.8, whole. |
| `hand_dryer` | Restroom | 0.480 x 0.520 x 0.222 | 128 | 2 | Restroom hand dryer, 0.25 wide and 0.30 tall (y 1.10 .. 1.40) and 0.21 deep: a white enamelled cover with a chrome push button and grill slots, a nozzle under it; back on the wall plane z = 0, centred on x = 0, clean. |
| `conference_table` | Meeting room | 2.400 x 0.744 x 1.100 | 136 | 2 | Conference table 2.4 x 1.1 m, top at 0.74 m: wood-grain laminate with a dark edge band and a small cable port, two grey panel legs and a steel stretcher. Origin at the footprint's centre on the floor; the chairs are Office Props' |
| `wall_storefront` | Glass entrance | 2.000 x 3.000 x 0.115 | 411 | 2 | Building entrance wall, 2 m wide and 3 m tall, on the north edge of the cell: aluminium and dark glass (the night outside) with the double doorway of wall_doorway_double (x -0.9 .. 0.9, 2 m tall) for door_glass_left and door_glass_right, an aluminium transom bar, a glass transom above and a narrow sidelight each side |
| `wall_storefront_glazed` | Glass entrance | 2.000 x 3.000 x 0.115 | 392 | 2 | Building facade wall, 2 m wide and 3 m tall, on the north edge of the cell, without a doorway: an aluminium kick rail, two dark glass lower panes split by a mullion, an aluminium transom bar and a dark glass upper pane (the night outside). Meets wall_storefront bar to bar |
| `decay_leak` | Decay | 0.600 x 3.000 x 0.000 | 24 | 2 | A water run down a wall from the ceiling: a card 0.6 m wide and 3.0 m tall on the wall face (2 mm off it), a stain spreading from the top, streaks down and a damp patch at the foot. wet: dark, glossy streaks; dried: pale tide marks. Origin bottom centre, no collision |
| `decay_puddle` | Decay | 1.600 x 0.000 x 1.100 | 24 | 2 | A flat puddle decal on the floor, about 1.6 x 1.1 m, irregular 1-bit edge, 3 mm above the floor: dark wet water with a pale reflection streak. clear: grey water; rusty: brown, with a tide ring. No collision |
| `decay_stain` | Decay | 1.200 x 0.000 x 0.900 | 12 | 2 | A flat stain decal for carpet, about 1.2 x 0.9 m, 3 mm above the floor. water_ring: pale tide rings; dark: a dark damp patch with mildew flecks. No collision |
| `decay_tile_fallen` | Decay | 0.694 x 0.024 x 0.647 | 80 | 4 | Fallen acoustic ceiling tiles on the floor: single, one tile lying askew with a snapped corner; pile, two stacked tiles, one broken in two halves leaning on them, and crumbs. 0.5 m squares, 1.5 cm thick; stained or clean faces. Origin at the footprint's centre on the floor, no collision |

Models are named `<piece>__<finish or state>`: walls, wall pieces, corners and columns `mustard` (default), `mustard_stained`, `cream`, `mint`, and from 2.0 `mustard_aged`, `cream_aged`, `mint_aged`; floors `carpet` (default), `carpet_damp`, `carpet_tile`, `linoleum`, `vinyl`; 2.0's pieces their states (`lift_doors__open`, `toilet__broken` ...).

## Use other Liminal PSX textures

UVs are world-aligned at 1 UV = 2 m, so any 128 x 128 texture of *Liminal PSX Textures* drops onto any piece at its real size: in Godot, swap a surface material (surfaces are named by role: wall, floor, ceiling, baseboard, frame...); in other engines, swap the material's texture.

## Works with

- *Liminal PSX Office Props* (https://cordatix.itch.io/liminal-psx-office-props): with both in one Godot project the floor builder furnishes the rooms.
- *Liminal PSX Textures* (https://cordatix.itch.io/liminal-psx-textures): every texture of the series fits every piece at its real size.
- All Cordatix packs in one purchase: Cordatix PSX Mega Pack (https://cordatix.itch.io/cordatix-psx-mega-pack).

## License

Use in unlimited personal and commercial projects. Edit freely. Do not resell or redistribute the assets themselves. Credit appreciated but not required. See LICENSE.txt.

## What's new in 2.0 (2026-11-17)

- 26 new pieces in 69 models: a working lift (its wall, doors, call panel and car), glass partitions and a glass door, a restroom (tiled walls and floor, stalls and their doors, toilet, urinal, vanity counter, mirror, hand dryer), a conference table, a glass entrance and a glazed facade, and decay (a leak, a puddle, a carpet stain, fallen ceiling tiles).
- 39 aged models: 13 of 1.1's pieces in three aged finishes, the builder's default; 1.1's classic finishes stay.
- The floor builder (`CordatixOfficeFloor`) with three presets, and the endless corridor (`CordatixEndlessOffice`).
- 2.0's demo (`demo/office_demo.tscn`) is the main scene; 1.1's demo level stays (`demo/showcase.tscn`).
- 1.1's 86 GridMap items keep their numbers; 1.1's files keep their paths and names.

## What's new in 1.1 (2026-10-23)

- EXIT signs glow softly: their light is weaker, reaches a little farther and is paler, so the red sign no longer draws a hard-edged disc on the ceiling and the green one no longer floods its corridor.
- Godot 4.3 lights the demo as newer versions do: its project.godot allows 32 lights per mesh, not 16, which 4.3 needs for the walls and cubicles (README, Godot step 6).
- Doors swing open away from the player, from whichever side they come, and open again out of their way if the player turns back as one closes (door.gd's open_away, on by default; turn it off for a door that always opens one way, as in 1.0). Every door now opens about 3.4 m before its doorway from both sides (from one side, 1.0's opened only about 1.5 m before it).
- No dotted seams under the PSX look where pieces meet: walls, baseboards, the half wall, the stairs' top step, the stairwell's slab edges and the rails around missing ceiling tiles now share their edge vertices with the next piece. A new test scans every join in the demo levels.
- Columns, cubicle panels and posts, stairs, railings, baseboards and the elevator doors are cut into 0.5 m quads like the walls and floors, so the PSX look's affine warping keeps their lines straight.
- Thin parts no longer show dotted lines: door jambs, window sills and door edges are painted cream, cubicle rails, posts and railings use plain stretches of their metal textures (rust specks and rivets read as dots on them), and cubicle panel backs sit 2.5 cm in from their posts, so no line runs up a joint.
- Baseboards end with a closed face at every doorway and wrap the outer corner post; the missing ceiling tiles' rails lie flush with the ceiling, over a plenum box for each hole.
- Blender: every asset's preview in the Asset Browser shows its own piece (in 1.0 most showed another piece).
- FBX files find their textures in FBX/textures/ by a relative path; 1.0's led into our build folder and did not resolve.
- cordatix/shared/ has the series' newest PSX shaders, the same as in the Haunted PSX packs: in the PSX look, opaque materials no longer shade themselves under shadow-casting lights, and glass stays see-through.

## Updates

Updates are free: download the new zips from the store page and copy them over the old files. Every Godot resource keeps the same UID across versions, so your scenes stay connected. Copying replaces the shipped files: keep your own edits to the kit's scripts, materials or shaders in copies. 2.0 changes none of 1.1's models, scenes or GridMap ids; the GridMap library gains the new items after 1.1's. The zip carries its build date, so Godot reimports changed files by itself; if one still looks old, close Godot and delete the project's `.godot/imported` folder.

Store: https://cordatix.itch.io/liminal-psx-office-kit
Rate it: https://cordatix.itch.io/liminal-psx-office-kit/rate
Made with procedural code and AI assistance, checked with automated tests and in-engine renders.
