# Cordatix PSX Horror Village v2.0

A PS1-style mountain village left empty one night in the 1990s, for horror games, for Godot 4, Unity, Unreal and Blender: 161 pieces (329 models in their finishes and looks): a modular house kit (outside walls in stone, render or timber, doors, windows and shutters, floors, a stair, roofs in slate, shingle or tin, chimneys, a balcony); the village's centre: The Vrana Inn (its long taproom windows, its sign, the soot of the fire that closed it), the village hall (tall windows, a stage, a VILLAGE HALL board and a bell turret with a stopped clock and a bell that swings), the six o'clock bus with its folding door, a tractor and a small car (each lived in and abandoned); ground tiles (dirt roads that join PSX Horror Forest's trail, cobbled lanes, the square, a mill stream with its bend and a stone footbridge), the street (well, trough, power poles, lamps, the bus stop, a phone box, a post box, a milk stand, the village's signs), garden sheds, an outhouse and garden beds, dry-stone walls, fences and gates, a cemetery, the village's trees (lime, apple, walnut, plum, poplar), and cards of soot, damp and debris for abandoned houses. In Godot, a house builder makes a whole house from a few numbers, or a whole building from a preset (the inn, the hall), and the empty village lights up the house you just left. Free for commercial use (LICENSE.txt).

**New in 2.0** (free for everyone who owns the pack):

- The village's centre: The Vrana Inn (its long taproom windows and its crow sign; abandoned, burnt inside) and the village hall (tall windows, a stage, its VILLAGE HALL board, a bell turret with a clock stopped at five past six and a bell that swings: `CordatixVillageBell`, a signal on each stroke for your own sound; the pack has no sound file).
- The six o'clock bus with its folding door (walk in), a tractor and a small car, each lived in and abandoned.
- The street and the yards filled out: a phone box, a post box, a street bin, a milk stand, a garden shed, an outhouse, garden beds, the mill stream's bend and a stone footbridge, walnut, plum and poplar trees, burdock.
- The house builder: `preset` (`inn` or `hall`: a whole building from one word), `burnt` and `decay` (years of neglect: damp, debris, nettles and ivy, a roof fallen in, the front door off).
- Ready houses for the inn, the hall and a longhouse, furnished; ready scenes of the inn on its lane, the hall on its square and the bus at its stop (`scenes/inn.tscn`, `hall.tscn`, `bus_stop.tscn`).
- 31 new props, lived in and abandoned (the inn's taproom, the hall, a bathroom and a cellar).

**Try it in two minutes:** press F5. The bus stands at the roadblock ahead of you (E opens its door). Walk up into the square and take the lane east: the lot at its end holds the inn; B builds the hall in its place and G rings its bell; Y turns the whole village from lived in to abandoned. In your own scene: add a `Node3D`, attach `scripts/village_house.gd`, set `preset` to `hall` and tick `build_now`.

**Updating from 1.1:** copy 2.0's `cordatix` folder over yours (or open the new project); no file of 1.1's was removed or renamed, and the house builder lays out 1.1's houses exactly as before, so your levels stay as they are (a few textures and scripts were improved: the whitewash's and the render's cracks are fainter, the render's damp streaks shorter).

## The downloads

- `Cordatix_PSXHorrorVillage_v2.0.zip`: start here: the Godot project's first part, the kit (the house builder and its presets, the empty village, wires, looks, doors, lamps and the bell, the ready houses and scenes, the kit's demo); with it alone F5 opens the kit's demo
- `Cordatix_PSXHorrorVillage_v2.0_Godot_2.zip`: the Godot project's second part, the props (every prop on both sides, pickups, locks, setups, the ready houses furnished, the village's demo with its houses furnished, the props' lane demo): unzip it into the same folder as the first, and F5 opens the furnished village
- `Cordatix_PSXHorrorVillage_v2.0_GLB_1, _2.zip`: the kit's GLB: every piece in every finish (textures embedded) and the ready houses (in two zips: unzip both into the same folder)
- `Cordatix_PSXHorrorVillage_v2.0_OBJ.zip`: the kit's OBJ + MTL: every piece in every finish and the ready houses, with the textures
- `Cordatix_PSXHorrorVillage_v2.0_FBX_1, _2.zip`: the kit's FBX for Unity and Unreal: every piece in every finish and the ready houses, with the textures, and the pieces' overview sheet (in two zips: unzip both into the same folder)
- `Cordatix_PSXHorrorVillage_v2.0_Blender_1, _2.zip`: the kit's Blender files: the pieces' asset library and the ready houses (in two zips: unzip both into the same folder)
- `Cordatix_PSXHorrorVillage_v2.0_Props_GLB.zip`: GLB: every prop's variant (textures embedded)
- `Cordatix_PSXHorrorVillage_v2.0_Props_GLB_Setups.zip`: GLB: the props' setups and the ready houses' furnishings, a file a side (textures embedded, with their lights)
- `Cordatix_PSXHorrorVillage_v2.0_Props_OBJ.zip`: OBJ + MTL: every prop's variant, with the textures
- `Cordatix_PSXHorrorVillage_v2.0_Props_FBX_1, _2.zip`: FBX for Unity and Unreal: every prop's variant, with the textures, and the props' overview sheets (in two zips: unzip both into the same folder)
- `Cordatix_PSXHorrorVillage_v2.0_Props_Blender.zip`: Blender: the props' asset library and their setups as collections

Every download unzips into the same folder; README, LICENSE, Catalog, Catalog_Props, KitHouses, Emerge and Icons are the same in each. Godot users need the first two: the kit and its props in one project. For other engines the kit's models are in GLB, OBJ, FBX and Blender, the props' in the five Props downloads.

## What is inside

- **Walls, gables and ivy (20):** corner, corner low, gable 4, gable 6, gable 6 plain, gable 8, ivy, partition, partition door, wall, wall broken, wall door, wall hall window, wall ruin, wall shopfront, wall slats, wall taproom, wall wide, wall window, wall window small.
- **Doors, windows, shutters, signs, balcony and hood (20):** balcony, balcony end, boards door, boards window, canopy, door house, door inner, door wide left, door wide right, shop window, shutter left, shutter right, sign hall, sign hall fallen, sign inn, sign inn fallen, window, window hall, window small, window taproom.
- **Floors (5):** floor, floor upper, floor upper holed, floor upper stairwell, floor upper stairwell open.
- **The stair, the fireplace and its fire (3):** fireplace, hearth fire, stairs.
- **Roofs, the bell turret and its bell (11):** belfry, bell, roof 4, roof 4 end, roof 4 holed, roof 6, roof 6 end, roof 6 holed, roof 8, roof 8 end, roof 8 holed.
- **Chimneys (7):** chimney 4, chimney 4 short, chimney 6, chimney 6 short, chimney 8, chimney 8 short, chimney stack.
- **The mill's and the hall's parts, the cards of soot, damp and debris (15):** damp eaves, damp eaves b, damp foot, damp foot b, damp foot door, damp in, damp in b, debris floor, debris floor b, soot ceiling, soot floor, soot plume, soot wall, soot wall b, stage.
- **Ground tiles (18):** grass, lane bend, lane cross, lane straight, lane t, millstream bend, millstream bridge, millstream end, millstream straight, road bend, road cross, road end, road straight, road t, road to trail, slope, square, yard.
- **Walls, fences and gates (8):** drystone, drystone broken, drystone corner, drystone end, drystone gap, fence boards, fence wattle, gate farm.
- **The street, the square and the yards (28):** barrier, bench, bin street, bus shelter, bus stop, garden bed, garden shed, garden shed door, lamp wall, milk stand, milk stand abandoned, mill race, notice board, outhouse, outhouse door, phone box, phone box door, pole lamp, pole loudspeaker, pole power, post box, sign grocery, sign road closed, sign village, transformer, trough, waterwheel, well.
- **Vehicles (6):** bus, bus abandoned, car, car abandoned, tractor, tractor abandoned.
- **The bus's door (1):** bus door.
- **The cemetery (11):** cemetery gate, cemetery gate left, cemetery gate right, cemetery wall, cemetery wall corner, grave kerb, grave rail, grave slab, headstone peaked, headstone round, headstone slab.
- **Trees (5):** tree apple, tree lime, tree plum, tree poplar, tree walnut.
- **Plants (3):** burdock, hedge, nettles.

And 10 ready houses built of them (cottage, house balcony, house render, grocery, barn, mill house, abandoned, inn, hall, longhouse): Godot scenes in `houses/`, one model each for the other engines in `GLB/ready/`, `FBX/ready/`, `OBJ/ready/` and the .blend of `Blender/`. Every piece, its finishes, size, triangles, collision and words: `Catalog.csv`.

## Finishes and looks

A piece comes in the finishes of its kind; a finish whose surfaces would be the same as the first's has no file of its own:

- wall (18 pieces): stone (the piece's own name), render (__render), timber (__timber)
- roof (11 pieces): slate (own name), shingle (__shingle), tin (__tin)
- floor (5 pieces): boards (own name), flags (__flags)
- window (7 pieces): dark glass (own name), lit (__lit), broken (__broken)
- paint (6 pieces): weathered (own name), green (__green), oxblood (__oxblood)
- look (27 pieces): autumn (own name), summer (__summer), winter (__winter), burnt (__burnt)

The ground tiles, trees and plants have the four looks of PSX Horror Forest; the man-made pieces have one, and in Godot the winter look dusts what faces up on them with snow (roofs, sills, wall tops) and the burnt look soots them, by shader.

## Scale and how the pieces go together

- Metres, +Y up, -Z north, 2 m cells. A storey is 3.2 m floor to floor; a room under an upper floor is 3.0 m high (the series' ceiling); every floor's top is 2 cm over its storey's base.
- An outside wall is 0.3 m thick and stands on its cell's north edge, inside it: its outer face (stone, render or timber) on z = -1.0, facing north, its room face (whitewash, or boards in timber) on z = -0.7. Turned 90 degrees about its cell's middle it stands on another edge; stacked 3.2 m up it is the next storey. The corner piece covers the outside corner of two walls, its stones 3 cm proud. Partitions are 0.1 m.
- Doorways are the series' 1.0 x 2.1 m, windows 0.8 x 1.2 m with the sill 0.9 m up, small windows 0.6 x 0.6 m. A door leaf, a window, a shutter or the boards are modelled in their wall's own space: given the same transform as their wall they stand in its opening (a door's hinge line is in the Catalog's words).
- Roofs are gable roofs pitched 40 degrees over a 4, 6 or 8 m span (a house two to four cells deep): a roof piece is one cell along the ridge, the whole span across, the ridge on its z = 0; the eaves overhang the walls 0.5 m, the `_end` piece the gable 0.4 m. Roofs, gables and chimneys sit on the top of the walls under them: their y = 0 is that top.
- Ground tiles are 4 x 4 m, their edges level, so any two meet; a road or a lane meets an edge at its middle, 3 m wide. `road_to_trail` narrows to the 1.2 m trail of PSX Horror Forest's trail tiles.
- Low poly, flat shaded: 4 to 1654 triangles a piece; textures at most 256 px in at most 64 colours with the PS1 dither, for nearest filtering; 64 px a metre; large faces split into 0.5 m quads (the PS1's affine texture mapping bends long triangles).
- Leaves, ivy and broken glass are 1-bit cut-out (alpha clip, never blended) on two-sided geometry; water is the one soft, blended surface.

## Godot 4

Godot 4.3 or newer (made in 4.3, tested in 4.3 and 4.7.2), the Compatibility renderer. Unzip the two Godot downloads into the same folder, open its `Godot` folder as a project and press F5 for the village's demo with its props (`res://cordatix/psx_horror_village_props/demo/village_furnished.tscn`: the demo below, every ready house in it furnished and, out of doors, the night they left by the road, a washing line behind the farm's cottage, the farmyard outside the farm's wall and the fenced cemetery beside the old walled one; Y turns the whole village from lived in to abandoned, E takes things and opens what opens); with the first download alone F5 opens the kit's own demo, unfurnished (`res://cordatix/psx_horror_village/demo/village_demo.tscn`; the main scene, `demo/start.tscn`, picks one). Or copy its `cordatix` folder into your project. The kit is under `res://cordatix/psx_horror_village/`, its props under `res://cordatix/psx_horror_village_props/` with their own lane demo (`demo/showcase.tscn`; see *The props*), the series' shared shaders under `res://cordatix/shared/`.

### The demo

The road comes up from the forest at night, past the six o'clock bus stopped at the roadblock (E opens its folding door; walk in) and the village's sign, into the square: the grocery, the well, the trough, the bus stop. A lane runs east between houses under power lines to the lot where the house builder stands: it holds the inn (the builder's preset `inn`), B builds the hall in its place (preset `hall`: G rings its bell), then 1.1's six houses in turn; the farm lies west, the mill by its stream, the cemetery north-east. The village is empty, but walk into a house and out again and its lights come on behind you; walk back and they go out before you reach the door; the street lamp you walk under dies and comes back behind you. 2.0's places also stand ready in `scenes/`: `inn.tscn` (the inn on its lane), `hall.tscn` (the hall on its square) and `bus_stop.tscn` (the bus at its stop on the road): open one in the editor or instance it in your level.

In it: 11 houses (827 of their pieces), 124 doors, gates and shutters that open, 5 lamps, 3 poles strung with 6 wires.

Keys: WASD and the mouse, Shift to run, E opens a door, F a hand lamp, 1-4 the looks (autumn, summer, winter, burnt), P the PSX look, B the lot's next house, G rings the hall's bell (when the lot holds the hall), R back to the start. The line at the foot of the screen says the look, how many houses burn and what your last footstep landed on.

### The house builder: CordatixVillageHouse

Add a `Node3D`, attach `scripts/village_house.gd`, and set its numbers: `width` (cells along the ridge, 2 or more) and `depth` (2, 3 or 4: a 4, 6 or 8 m span), `storeys` (1 to 3), `walls` (each storey's: stone, render, timber, or slats for a hay loft; a shorter list repeats its last), `roof` (slate, shingle, tin), `floor` (boards, flags), `door` (the front door's column on the south side), `windows` (empty: the default openings; or a letter a cell for each side: w window, s small window, d door, x plain wall, b broken through, WW a wide opening, SS a shopfront, TT the inn's long taproom window, h the hall's tall window), `shutters` and their paint (none on a boarded window), `chimney` (west or east: a fireplace below, a stack through the storeys, the chimney through the roof, at the end's middle (on the ridge's line in a 4 m span); the cells it stands in are plain, and a 6 m gable over it has no loft window: `gable_6_plain`; a one-storey house's stack rises from the fireplace's breast: `chimney_*_short`), `stair` (a stair up each storey along the north wall in cells 1 and 2, those cells of the north side plain, in a house four cells wide or more: open floor at its foot and its head; a three-storey house's first floor takes `floor_upper_stairwell_open`, the next stair's foot where the railing would be), `partition` (an inside wall with a door), `balcony`, `canopy` (a door hood), `state` (lived or abandoned: broken and boarded windows, a door boarded or left ajar, a roof stretch fallen in, by `seed`), `lit` and `locked`; 2.0's: `hanging_sign` (the inn's sign over its door or the hall's board over its doors; abandoned, the fallen one), `belfry` (the bell turret and its bell on the ridge's middle), `stage` (a platform against the north wall's middle), `holed_floor` (abandoned, a cell's upper floors broken through), `burnt` (abandoned, the ground storey after a fire: soot on its walls, ceilings and floors, plumes over its openings), `decay` (abandoned, years of neglect: damp and stains outside and in, debris on the floors, nettles and ivy at the walls, a roof stretch always fallen in, the front door off its hinges, shutters fallen) and `preset` (inn or hall: the whole building's numbers, every build; state, seed, lit and locked stay yours). Tick `build_now` in the Inspector (at runtime it builds itself if it has no pieces). Its pieces are the kit's own scenes, so the house is walkable, its doors and shutters work and its collision is there; to edit a built house by hand, make its children local. `layout()` returns the pieces it would place; `window_nodes()`, `door_nodes()`, `has_inside(position)`. Signal `built(pieces)`.

The ready houses in `houses/` are this builder's numbers saved with their pieces (cottage, house balcony, house render, grocery, barn, mill house, abandoned, inn, hall, longhouse).

### The empty village: CordatixVillagePresence

`scripts/village_presence.gd`, on a Node over your village (`village`; empty: the scene). The house the player just left lights up once they are `leave_distance` metres out and `delay` seconds have gone: its unbroken windows glow, a lamp burns in each storey, its front door stands ajar (`house_lit`). A lit house goes dark as the player comes within `approach_distance` (`house_dark`); at most `max_lit` burn at once. The street lamp the player walks under falters twice a second for a moment and goes out, and comes back once they are `lamp_return` metres past it (`lamp_died`, `lamp_back`). Now and then a gust bangs an open shutter near the player (`shutter_banged`). Turn each rule off (`houses_enabled`, `lamps_enabled`, `gusts_enabled`) or call `light_house()` and `darken_house()` from your own story. No light flashes more than three times a second.

### Poles and wires: CordatixVillageWires

`scripts/village_wires.gd`, on a Node3D: put `pole_power` and `pole_lamp` scenes under it in the order the line runs and tick `build_now`: it strings a wire from each insulator to the same one on the next pole, sagging (`sag` metres a metre of span), swaying in steps in the wind (`sway`). At runtime it strings them if they are missing.

### Looks, doors, lamps and the wheel

- `CordatixVillageLook` (`scripts/village_look.gd`): `set_look("winter")` swaps every village piece that has a look of its own, snows or soots the man-made ones, sets the fog, the ambient light and the moon and lets leaves, fireflies, snow or ash fall round the camera (not inside a house: `shelter_in_houses`); `set_psx(true)` turns the series' PSX look on. With PSX Horror Forest in the project, its look node and this one follow each other.
- `CordatixVillageDoor` (`scripts/village_door.gd`, on every scene in `doors/`: the house doors, the barn's and the cemetery's leaves, the farm gate, the shutters, the bus's folding door, the phone box's, the garden shed's and the outhouse's doors): `key` (E) within `reach` opens and shuts it, a house door away from the player (an inside door next to a room one cell wide always into the wider room); `locked` (it rattles), `ajar_deg`, `start_open`, `bang()`; signals `opened`, `closed`, `rattled`. Instanced at its wall's transform times its hinge (the house builder does it), it hangs in its opening.
- `CordatixVillageLamp` (`scripts/village_lamp.gd`, on the scenes in `lamps/`): `set_on()`, `die()` (it falters and goes out), `revive()`; `broken`; signals `went_out`, `came_on`.
- `CordatixVillageWheel` (`scripts/village_wheel.gd`, `scenes/waterwheel.tscn`): the mill's wheel turns, `rpm`, in steps; `stop()`, `start()`.
- `CordatixVillageBell` (`scripts/village_bell.gd`, on `pieces/bell.tscn`; the hall's ready house carries it in its turret): `ring(n)` swings the bell on its headstock `n` times (`swing_deg`, `period`, `strokes`; `ringing` keeps it ringing), in steps (`steps` a second); signal `rang(stroke)` each time the clapper strikes: play your own sound on it. The pack has no sound file; the bell has no light.
- `scenes/`: the square, a lane, the farm, the roadblock, the cemetery, the mill, the inn on its lane, the hall on its square, the bus stop on the road: the pieces and ready houses where they stand on flat ground; `data/scenes.json` lists the same places, each house as its pieces, for other engines.
- `pieces/`: a scene per piece in each finish, with its collision, light and footstep surface (metadata `cordatix_surface`, one a piece, its main one by area: wood, rock, gravel, grass, dirt, metal, water, snow, ash, ...). The pack has no sounds: your footstep sounds choose by it.

Tested in Godot 4.3 and 4.7.2: 54 checks of the house builder (every ready house the same as its layout, the nine lived-in ones closed, a player walking up every storey of a three-storey house it builds), the empty village, lamps, wires, looks, doors and the demo (it runs, its empty village lights the house its walker leaves), all passed.

### Hooks for your game

- Houses (`CordatixVillageHouse`): signal `built(pieces)`; `build()`, `layout()`, `has_inside()`.
- The empty village (`CordatixVillagePresence`): signals `house_lit`, `house_dark`, `lamp_died`, `lamp_back`, `shutter_banged`; `light_house()`, `darken_house()`, `is_lit()`.
- Doors (`CordatixVillageDoor`): signals `opened`, `closed`, `rattled`; `open()`, `close()`, `toggle(from)`, `bang()`. Set `key` to `KEY_NONE` and call them from your own interaction system.
- The look (`CordatixVillageLook`): signal `look_changed(name)`; `set_look()`, `next_look()`, `set_psx()`.
- The bell (`CordatixVillageBell`): signal `rang(stroke)`; `ring(n)`, `is_ringing()`.
- Navigation: bake a NavigationRegion3D over the ground and the houses (they are static colliders) with an `agent_radius` of 0.4 m or less (the doorways are 1.0 m; Godot's default 0.5 closes them), the doors open while you bake (a shut door is a collider). The stair's collision is a ramp.

## Unity, Unreal and other engines

GLB (textures embedded), FBX (with `textures/`) and OBJ + MTL (with `textures/`): one file per piece in each finish, 1 unit = 1 metre, and the ready houses in `ready/`, one model each. Set the textures to point (nearest) filtering; the leaves', ivy's and broken glass's materials to alpha clip (cut-out) at 0.5. A door leaf, window or shutter given its wall's transform stands in its opening; lit windows and lamps glow by their emission maps (`*_emit.png`).

## Blender

`Blender/` is an asset library: add the folder in Preferences > File Paths > Asset Libraries; the pieces are grouped by kind, each with its preview and words, and the ready houses are assets in `Cordatix_PSXHorrorVillage_ReadyHouses.blend`.

## The props

PS1-style low-poly props of a 1990s mountain village left empty one night: its kitchens, living rooms and bedrooms, its shop, its yards and farms, the night they left and its dead. Every prop comes lived in and abandoned; things a player takes come with inventory icons; things open by hand or with a tool; ready-made setups fit houses built with the village kit, and the kit's seven ready houses come furnished.

- **138 props in 316 variants**, 10-2218 triangles each: every state is its own ready model
- **Lived in and abandoned:** every prop comes twice, the night before the village was left and years later (dust, faded colour, rust, mould; a door ajar, a drawer pulled out, a sheet thrown over), as two models with the same origin; in Godot the demo's key switches the whole street, and `sampler/house_years.gd` (the devlog's script, MIT) switches one house, its walls too
- **12 things a player takes**, each with a 128 x 128 inventory icon and a ready pickup scene; **15 things that open**, by hand or with a tool (the bolt cutters cut the cellar's padlock, the fuel can starts the generator)
- **12 ready-made setups**, each on both sides: Godot scenes, GLB files and Blender collections with their lights; the room setups are made for houses built with the village kit's house builder, each with its house numbers (*Setups* below)
- **The village kit's 11 ready houses furnished:** in Godot, a `CordatixVillageFurnish` node under one of its ready houses furnishes the ground floor on both sides and ages the house with it; for other engines each furnishing is a GLB a side and a Blender collection on the origin of the kit's `GLB/ready/<house>.glb`, and `KitHouses.json` (beside the Catalog in every zip) gives every prop's place
- **Lights and motion:** 13 lit variants carry their own light in Godot (a table gives it for other engines), the fire's flicker within 3 bright flashes a second; `generator`, `laundry_sheets`, `laundry_shirts` and `swing_seat` move on their own (looping clips in the GLB, FBX and .blend)
- Real-world sizes in metres; the setups fit the village kit's 2 m cells, its floors 2 cm over a storey's base and its walls' room faces
- Formats: Godot 4.3+ project (a scene per variant, pickups, locks, setups, a demo), GLB, OBJ + MTL, FBX (Unity, Unreal) and a Blender asset library
- Textures: 64 px a metre, about 128 on faces and lettering, at most 256 px and 64 colours, nearest filtering

### What's inside

- **The kitchen** (15 props, 36 variants): `bread_bin`, `bucket_enamel`, `chair_kitchen`, `coffee_grinder`, `dresser_kitchen`, `jars_preserves`, `kettle`, `log_basket`, `pan_iron`, `place_setting`, `pot_enamel`, `range_kitchen`, `sink_kitchen`, `stool`, `table_kitchen`
- **The living room** (14 props, 34 variants): `armchair`, `clock_wall`, `coffee_table`, `lamp_ceiling`, `newspapers`, `plant_pot`, `radio_cassette`, `rug`, `sewing_machine`, `sofa`, `tv_portable`, `tv_table`, `wall_rug`, `wall_unit`
- **The bedroom** (8 props, 20 variants): `alarm_clock`, `bed_wood`, `chest_drawers`, `clothes_airer`, `coat_rack`, `ironing_board`, `wardrobe`, `washstand`
- **The night they left** (4 props, 10 variants): `bag_checked`, `bundle_sheet`, `pram`, `suitcase`
- **The village shop** (13 props, 32 variants): `bottle_milk`, `bread_rack`, `cash_register`, `crate_bottles`, `flour_bag`, `freezer_chest`, `price_board`, `sacks_paper`, `scale_counter`, `shelving_shop`, `shop_counter`, `sign_open`, `sweets_jar`
- **The farm** (13 props, 30 variants): `beehive`, `chicken_coop`, `dog_kennel`, `handcart`, `hoe`, `ladder_orchard`, `milk_churn`, `pitchfork`, `rake_hay`, `sawhorse`, `scythe`, `tool_rack`, `wheelbarrow`
- **The yard: washing, play and fuel** (10 props, 24 variants): `bicycle`, `cellar_hatch`, `gas_cylinder`, `generator`, `laundry_sheets`, `laundry_shirts`, `swing_frame`, `swing_seat`, `washing_line`, `washtub`
- **The dead** (18 props, 44 variants): `body_shrouded`, `cemetery_railing`, `cemetery_railing_b`, `cemetery_railing_gate`, `cemetery_railing_post`, `coffin`, `grave_lantern`, `grave_mound`, `grave_open`, `grave_vase`, `headstone_concrete`, `headstone_double`, `headstone_portrait`, `marker_iron`, `marker_roofed`, `pickaxe`, `tomb_chest`, `trestles`
- **Things a player takes** (12 props, 24 variants): `apple`, `binoculars`, `bolt_cutters`, `bread_loaf`, `dog_collar`, `egg_basket`, `fuel_can`, `honey_jar`, `jar_preserves`, `sausage_ring`, `sickle`, `village_map`
- **The Vrana Inn** (12 props, 24 variants): `back_bar`, `bar_counter`, `bar_stool`, `beer_keg`, `beer_tap`, `bench_inn`, `coat_hooks`, `glasses_tray`, `guest_book`, `jukebox`, `stove_tiled`, `table_inn`
- **The village hall** (9 props, 18 variants): `chair_folding`, `chair_stack`, `honour_board`, `lectern`, `meeting_papers`, `piano_upright`, `radio_desk`, `stove_hall`, `table_trestle`
- **The bathroom** (6 props, 12 variants): `bathtub`, `laundry_basket`, `toilet`, `towel_rail`, `washbasin`, `water_heater`
- **The cellar** (4 props, 8 variants): `coal_heap`, `potato_crates`, `shelf_preserves`, `wine_barrels`
- **Setups** (12): `bedroom`, `cemetery`, `farmyard`, `generator_shed`, `kitchen`, `living_room`, `night_they_left`, `open_grave`, `shop`, `tomb`, `wake`, `washing_yard`
- **The village kit's ready houses furnished** (11, Godot): `kit_abandoned`, `kit_barn`, `kit_cottage`, `kit_grocery`, `kit_hall`, `kit_house_balcony`, `kit_house_render`, `kit_inn`, `kit_inn_upstairs`, `kit_longhouse`, `kit_mill_house`

### Folders

| Folder | What it is |
|---|---|
| `Godot/` | The Godot 4.3+ project, the kit and the props in one: press Play for the village's demo; the props' lane demo is `cordatix/psx_horror_village_props/demo/showcase.tscn` |
| `GLB/` | One .glb per variant, textures embedded, nearest filtering; `GLB/setups/`: one .glb per setup and side, with its lights, and one per ready house's furnishing and side (`kit_<house>__<side>.glb`) |
| `FBX/` | One .fbx per variant (metres, +Y up) and `FBX/textures/`: each FBX names its textures relative to itself (`textures/<name>.png`), so keep the folders together |
| `OBJ/` | One .obj + .mtl per variant and `OBJ/textures/` |
| `Blender/` | `Cordatix_PSXHorrorVillageProps.blend`: every variant marked as an asset with a preview, and every setup and ready house's furnishing on each side as a collection asset under *Setups* (Blender 5.2) |
| `Icons/` | The inventory icons (128 x 128 PNG, transparent) and `icons.json` (each item's id, name, icon file and the variants that give it), for any engine |
| `Overview/props_*.png` | Contact sheets of every prop, lived in and abandoned (in the Props FBX zip) |
| `KitHouses.json` | The village kit's seven ready houses furnished: each house's furnishing, every prop's file name, place and turn on each side (see *The village kit's ready houses furnished*) |
| `Emerge.json` | Where something would climb out: the open grave's, the open coffin's, the open chest tomb's and the open cellar hatch's variants, each with its place in its own space (see *Godot 4: the props*, 14) |
| `Catalog_Props.csv` | Every prop: states (the first is the default), variants, the lived > abandoned pairs, mount, size (width x depth x height in metres, the default state), triangles, collision, lit states and their flicker, the variants with a physics scene and their mass, textures, the prop's words and each state's |

### Lived in and abandoned

- Files: `<prop>` is the default state, the first listed in `Catalog_Props.csv` (the lived side), `<prop>__abandoned` its abandoned twin; a prop with states of its own has `<prop>__<state>` and `<prop>__<state>_abandoned`: `wardrobe` (closed), `wardrobe__open`, `wardrobe__closed_abandoned`, `wardrobe__open_abandoned`.
- Every lived state has its abandoned twin (the `pairs` column of `Catalog_Props.csv` and `res://cordatix/psx_horror_village_props/data/props.json`). The two share their origin, so one replaces the other in place. Lit and running states have twins too: a lamp lit in a house left years ago, a television on by itself.
- In the demo, B switches the whole lane. It shows one side and switches the other off entirely (hidden, and out of physics and processing), so two things never share one place. The cottages switch with it: the free sampler's `surface_finish.gd` sets their walls', floors' and roofs' lived or abandoned textures (with Cordatix PSX Horror Village Textures in the project, any of its finishes).
- `cordatix/shared/scripts/cordatix_sides.gd` does this in your game: `place_setup()` instances a setup once per side (groups `cordatix_side_lived` and `cordatix_side_abandoned`, the first shown), `show_side()` switches every placed copy and `swap_in_place()` turns one placed prop into its other side. A taken item or an opened lock is taken or open on both sides; for a level of your own with one node per side, call `Sides.link_twins([$Lived, $Abandoned])` once (the demo does).

### Size, pivots and names

- Units are metres. +Y is up. Every prop's front faces +Z.
- **Floor props:** the origin is the middle of the footprint, on the floor. Table things stand on their own base: put them on the kitchen table's oilcloth (0.76 m), the dresser's counter (0.90 m), the draining board (0.86 m), the range's hotplate (0.85 m), the coffee table (0.45 m), the TV table (0.55 m), the wall unit's niche (0.72 m), the chest of drawers (0.85 m), the shop counter (0.95 m) or a shelving board (0.35, 0.80, 1.25 or 1.70 m).
- **Wall props** (`clock_wall`, `wall_rug`, `coat_rack`, `price_board`, `tool_rack`, `coat_hooks`, `honour_board`, `towel_rail`, `washbasin` and `water_heater`): the origin is the bottom middle of the back, on z = 0, so the prop sits flush on a wall; `coat_rack` hangs with its origin 1.15 m over the floor (its abandoned coat lies on the floor under it).
- **Hanging props** (`lamp_ceiling`, `sign_open`, `laundry_sheets`, `laundry_shirts` and `swing_seat`): the origin is the top (the hook, the line's axis, the beam) at y = 0; the laundry's pegs, round the line, reach 4 mm over it.
- **Sunk props** (`grave_open`, `cellar_hatch` open): their origin is the ground's level; the dark of the hole is a card 2 mm over it, so it reads on a flat floor, and the pit's walls and the cellar's ladder go down to 1.2 m under it, for terrain or a floor with a hole cut.
- **In a village house:** a setup placed on a 2 m cell's middle at a storey's base sits on the village kit's floor (its top 2 cm up) and against the cell's north wall (an outside wall's room face 0.7 m north of the middle). An inside wall's face is 0.9 m from the middle of the cell east of it and 1.0 m from the one west of it: against it, move the setup 0.2 or 0.3 m towards it.

### Godot 4: the props

1. Copy `Godot/cordatix/` into your project (keep the folder name). The props are in `cordatix/psx_horror_village_props/`. `cordatix/shared/` holds the series' shaders and scripts; `cordatix/psx_horror_village/` is the village kit; `cordatix/psx_horror_village_textures/` holds the free sampler's taste of Village Textures (the lane demo's cottage walls), byte for byte as in the free sampler and Cordatix PSX Horror Village Textures, so owning both never duplicates a file.
2. **Scenes:** `res://cordatix/psx_horror_village_props/props/` has a ready scene per variant: a StaticBody3D with the mesh and one to four box collision shapes (flat things walked over are a plain Node3D). Drag one into your level.
3. **Setups:** `res://cordatix/psx_horror_village_props/setups/<setup>__<side>.tscn`, listed in `data/setups.json`; see *Placing a setup*. Each holds its props and at most 4 lights; the props' own lights are hidden inside a setup.
4. **Lights and flicker:** 13 lit variants carry a light. A fire's `<variant>__flicker.tscn` adds `cordatix/shared/scripts/flicker_light.gd` (the candle pattern: a waver, never a flash).
5. **Physics props:** 68 variants also come as `<variant>__rigid.tscn`, a RigidBody3D with a real mass: the things a player carries or knocks over. The demo player pushes them.
6. **Pickups and icons:** the 12 things a player takes come as `<variant>__pickup.tscn` too: the prop's own scene with an Area3D named `Pickup` (`res://cordatix/psx_horror_village_props/scripts/pickup.gd`) holding the item's id, its name and its icon (`res://cordatix/psx_horror_village_props/icons/`); `res://cordatix/psx_horror_village_props/data/icons.json` lists them.
7. **Interaction contract** (shared by the Cordatix PSX Horror packs, so items work across them without code): the player node is in the group `player` and answers `has_item(id) -> bool`, `add_item(id, name, icon)` and `remove_item(id)`; `interact(player)` on a `Pickup` area or a lock's root does the rest, and `hint(player)` gives a prompt line. The demo's `player.gd` has a working inventory and `look_target()` (cast your ray with `collide_with_areas = true`: small things have only their `Pickup` area).
8. **Locks** (`<variant>__use.tscn`, `scripts/use_target.gd`): `cellar_hatch` opens with `bolt_cutters`, `generator` opens with `fuel_can` (used up) and every other one by hand: hold E (`bread_bin`, `cash_register`, `cemetery_railing_gate`, `chest_drawers`, `chicken_coop`, `coffin`, `dresser_kitchen`, `freezer_chest`, `radio_cassette`, `suitcase`, `tomb_chest`, `tv_portable` and `wardrobe`; the tomb's heavy lid takes longer). Opened, a lock turns into its open state at the same place; the `used` signal lets your game react.
9. **Moving props:** `generator`, `laundry_sheets`, `laundry_shirts` and `swing_seat` play their clip on an AnimationPlayer (`scripts/sway.gd`, `speed` 0 holds it), the collision still; a television's static cycles 4 frames (`flipbook.gd`, 12 a second) at one brightness, so it moves without flashing.
10. **PSX look:** `cordatix/shared/shaders/psx_materials.gd` turns any material into the PSX shader (`PSX.to_psx(mat)`); the demo toggles it with P.
11. **Many lights:** the project raises Rendering > Limits > OpenGL > Max Renderable Lights to 64 and Max Lights Per Object to 32 (Godot's defaults are 32 and 8; the props' lane needs at least 64 and 16); do the same in your project.
12. **One house's switch:** `res://cordatix/psx_horror_village_props/sampler/house_years.gd` (class `HouseYears`, MIT: the devlog's script, the free sampler's file byte for byte). Put it under a house: setting its `state` swaps every prop under the house for its twin in place, hands the state to any re-finish node in the house (a `state` and an `apply()`: Village Textures' finish, the free sampler's `surface_finish.gd`) and, when the house is the village kit's `CordatixVillageHouse`, rebuilds the house in that state (its windows broken and boarded).
13. **The village kit's ready houses furnished:** add a `CordatixVillageFurnish` node (`res://cordatix/psx_horror_village_props/scripts/kit_furnish.gd`) under one of its ready houses (`res://cordatix/psx_horror_village/houses/*.tscn`). When the game runs it places the house's furnishing (`setups/kit_<house>__lived.tscn` and `__abandoned.tscn`) on both sides; setting its `state` shows one side and has the kit's builder rebuild the house in it, only when its state or its lit windows change (`lit_windows`: its windows lit on the lived side; a rebuild makes the house's pieces anew, its doors new nodes, hand edits to its pieces lost: the house's `built(pieces)` signal is the place to connect to its new doors). A switch rebuilds a house and swaps its furniture in one frame, 10 to 50 ms a house: switch behind a fade or a blink, or one house at a time. The kit boards up some abandoned houses' front doors (the rendered house, the balcony house and the mill house): `free_door`, on by default, takes those boards off so a player inside is never shut in. Every furnishing is checked in its house's own pieces: nothing in the stair, the fireplace, the inside wall, a door's swing or before a window. Use it or `HouseYears` on a house, not both.
14. **Where something climbs out:** the open grave (both sides), the open coffin, the open chest tomb and the open cellar hatch carry a `Marker3D` named `Emerge` (metadata `cordatix_emerge`), at the middle of the opening where a creature of your own would come up from (the grave's pit and the cellar's ladder go down 1.2 m under it). For other engines `Emerge.json`, beside the Catalog in every zip, gives the same places (each variant's file name and the place in its own space, as `data/props.json`'s `emerge`). For something to come up before the player's eyes: hide the dead (`body_shrouded`) and swap the dug grave or the open coffin for its abandoned twin in place with `Sides.swap_in_place(node, "res://cordatix/psx_horror_village_props/")` (`res://cordatix/shared/scripts/cordatix_sides.gd`), then let your creature rise at the new scene's `Emerge`.

### The props' lane demo

`res://cordatix/psx_horror_village_props/demo/showcase.tscn`: a lane of stone cottages at night, built of the village kit's pieces, furnished with every setup: the kitchen, the living room, the bedroom, the shop, the yard, the night they left in the lane and the dead at its end. B switches every prop and the cottages' walls between lived in and abandoned; you carry a torch, take things into an inventory bar and open what opens. The village kit's seven ready houses stand furnished behind the lane (key 0), and B ages them too.

Demo controls: WASD move, mouse look, Shift run, B lived in / abandoned, E take or open what you look at (hold E to open by hand), L a torch, F the fire's flicker, P PSX look, G gallery of every variant, 1-9 the places (0: the village kit's ready houses), H help, Esc free the mouse.

### Unity

1. Copy `FBX/` (with `FBX/textures/`) into `Assets/`. Model import: Scale Factor 1, Convert Units on.
2. Materials: Extract Materials, assign the matching PNG from `textures/` if Unity did not find it.
3. Textures: Filter Mode **Point (no filter)**, Compression **None**, Wrap Mode **Repeat**; cut-outs (alpha): Alpha Clipping at 0.5.
4. Glow and lights: see below. Setups: import `GLB/setups/` with a glTF package (glTFast or UnityGLTF).

### Unreal Engine

1. Import the FBX files (Import Uniform Scale 1, Convert Scene Unit on): 1 m becomes 100 units.
2. Textures: Filter **Nearest**, Texture Group **2D Pixels (unfiltered)**; cut-outs: Blend Mode **Masked**.
3. Glow and lights: see below. Setups: import `GLB/setups/*.glb` (Unreal 5 imports glTF directly).

### Blender: the props

Add the `Blender/` folder as an asset library (Preferences > File Paths > Asset Libraries) and drag props or whole setups in, or open the .blend.

### Glow, lights and motion in other engines

The GLB, FBX and OBJ file of a lit state holds its model and its glow (`<texture>_emit.png`, about 1.2 times into the emission); its light lives in the Godot scene. Add the light this table gives, in the prop's own axes:

| Lit states | Type | Position x, y, z (m) | Colour | Energy | Range (m) | Flicker |
|---|---|---|---|---|---|---|
| `range_kitchen__lit`, `range_kitchen__lit_abandoned` | omni | -0.230, 0.520, 0.340 | #FF9E4C | 0.6 | 3 | candle |
| `lamp_ceiling__lit`, `lamp_ceiling__lit_abandoned` | omni | 0.000, -0.300, 0.000 | #FFC78C | 0.9 | 4.5 | steady |
| `tv_portable__on`, `tv_portable__on_abandoned` | spot, 120 deg cone, aimed 0.00, -0.15, 1.00 | -0.045, 0.170, 0.280 | #B2D6FF | 0.5 | 3 | steady |
| `freezer_chest__on`, `freezer_chest__on_abandoned` | omni | 0.000, 0.700, 0.000 | #BFE6FF | 0.4 | 2 | steady |
| `grave_lantern__lit`, `grave_lantern__lit_abandoned` | omni | 0.000, 0.100, 0.000 | #FFA85C | 0.4 | 1.5 | candle |
| `jukebox` | omni | 0.000, 0.700, 0.640 | #FFB26B | 0.5 | 3 | steady |
| `stove_tiled` | omni | 0.000, 0.450, 0.560 | #FF9E4C | 0.7 | 4 | candle |
| `stove_hall` | omni | 0.000, 0.500, 0.500 | #FF9E4C | 0.8 | 4 | candle |

- **Flicker** (a fire): each frame multiply the light and the glow by level = clamp(0.875 + 0.0625 sin(2 pi 1.7 t + a) + 0.04 sin(2 pi 3.9 t + b) + 0.0225 sin(2 pi 7.3 t + c), 0.75, 1), with a, b, c random phases per fire; never a flash.
- **Motion:** the moving props carry their clip in the GLB, FBX and .blend, looping; play it on the model's root and keep the collision on a parent that does not move. A setup's GLB with several moving props has one animation that moves them all, named after their clips (the washing yard's `sway`; abandoned, `sway+swing` with the swing that moves by itself).
- **Television static:** the GLB, FBX and OBJ show the first frame; the other three are in `FBX/textures/` and `OBJ/textures/` (`prop_vp_tv_static_1` to `_3`): swap the screen's texture and emission about 12 times a second.
- **Icons:** import `Icons/` as UI textures with point filtering and no compression.

### Placing a setup

Each setup comes as one scene (and one GLB and one Blender collection) per side, sharing one origin. Set it on the middle of a 2 m cell of a village house (the Cordatix PSX Horror Village kit's, or the free sampler's cottage) at its storey's base:
- **Floor setups:** the origin is the middle of the footprint; slide them where you like.
- **Room setups** fill whole cells of a room. Each is made for a house built with the village kit's house builder (`CordatixVillageHouse`) with the numbers the table below gives: its width and depth in cells, its storeys (a setup that hangs a lamp wants two: a one-storey house is open to its roof), its door's column, its windows (the kit's letters, a side's cells west to east or north to south: x plain, w a window, d a door). Set the setup's origin on the middle of the cell named (column from the west, row from the north, both from 0) at the storey's base, turned as given: there its walls are plain where it stands things and the door swings clear. `data/setups.json` holds the same numbers (`house`, `origin_cell`, `turn`) and the cells each fills (`cells`, from the origin, +z south). Each was checked in that house, both sides.
- **The village kit's ready houses:** their walls have windows, a stair and a fireplace where the room setups stand things, so each has a furnishing of its own (see *Godot 4: the props*, 13).
- `place_setup(parent, pack, name, position, turn)` in `cordatix_sides.gd` places both sides at once.

### Setups

| Setup | Kind | What it is | Items | Lights | House (the kit's builder) |
|---|---|---|---|---|---|
| `bedroom` | Room | A bedroom two cells wide and two deep: the village double bed against the back wall, the wardrobe and the chest of drawers, the coat hooks, the ironing board, a suitcase at the foot of the bed, binoculars on the chest of drawers. Lived in: the lamp on. Abandoned: the duvet grey, the wardrobe's door ajar, the drawers pulled out. | `bed_wood`, `wardrobe`, `chest_drawers`, `alarm_clock`, `binoculars`, `coat_rack`, `ironing_board`, `suitcase`, `lamp_ceiling` | 1 lived, 0 abandoned | 2 x 2 cells, two storeys (its lamp hangs from the upper floor), door in column 1, windows north `xx`, south `wd`, west `xw`, east `xw`; on the ground storey, origin on cell 0, 0, turned 0 |
| `cemetery` | Floor | The village cemetery, 14 x 12 m inside its iron railing, the gate in its south side and a path from it between twenty graves in four rows: polished black granite with an enamel photo, cheap cast concrete, family stones for two, roofed wooden markers, iron plates on stakes, fresh mounds under their boards and a stone chest tomb, grave lanterns and vases on their ledges. Lived in: the funeral was for the morning: a grave dug and waiting by the path, the coffin open on its trestles beside it with the dead under the shroud, lanterns lit. Abandoned: the railing rusted with bars gone, the stones leaning, the mounds sunk, the tomb's lid broken, and the waiting grave burst open from below, the trestles empty and the shroud thrown off on the path. | `cemetery_railing` x12, `cemetery_railing_b` x13, `cemetery_railing_gate`, `headstone_double` x3, `grave_vase` x6, `headstone_portrait` x4, `marker_roofed` x2, `headstone_concrete` x4, `grave_lantern` x7, `marker_iron` x3, `grave_mound` x2, `grave_open`, `trestles`, `pickaxe`, `tomb_chest`, `coffin`, `body_shrouded` | 4 lived, 1 abandoned | anywhere (outdoors or a floor setup) |
| `farmyard` | Floor | A village farmyard on open ground: the chicken coop with its basket of eggs, the kennel and the dog's collar, two hives, the wheelbarrow, the sawhorse with its log, the orchard ladder and a fallen apple, two milk churns, a pitchfork dropped in the yard. Abandoned: boards gone, the chain snapped, the hives open, rust. | `chicken_coop`, `egg_basket`, `dog_kennel`, `dog_collar`, `beehive` x2, `wheelbarrow`, `sawhorse`, `milk_churn` x2, `pitchfork`, `ladder_orchard`, `apple` | 0 | anywhere (outdoors or a floor setup) |
| `generator_shed` | Room | A shed two cells wide and two deep: the tool board on the back wall, the generator that wants fuel, the red fuel can, two gas cylinders, the bolt cutters for the cellar's padlock, a sickle and a pickaxe. Fill the generator from the can and it starts: it shakes and its lamp comes on. | `tool_rack`, `generator`, `gas_cylinder` x2, `fuel_can`, `bolt_cutters`, `sickle`, `pickaxe` | 0 | 2 x 2 cells, one storey, door in column 1, windows north `xx`, south `wd`, west `xw`, east `xx`; on the ground storey, origin on cell 0, 0, turned 0 |
| `kitchen` | Room | The kitchen of a village house, three cells wide and two deep: the range against the back wall between the painted dresser and the stone sink, the log basket and the bucket by them, the kettle and the stewpot on the hotplate, supper left on the oilcloth with two chairs and a stool, a loaf and a jar of plums to take, the cellar hatch in the floor. Lived in: the fire in, the lamp on over the table. Abandoned: the range cold and dusty, the plates fallen, the hatch's padlock still on. | `dresser_kitchen`, `log_basket`, `sink_kitchen`, `bread_bin`, `bucket_enamel`, `jars_preserves`, `coffee_grinder`, `pot_enamel`, `kettle`, `table_kitchen`, `place_setting`, `bread_loaf`, `jar_preserves`, `chair_kitchen` x2, `stool`, `cellar_hatch`, `range_kitchen`, `lamp_ceiling` | 2 lived, 0 abandoned | 3 x 2 cells, two storeys (its lamp hangs from the upper floor), door in column 1, windows north `xxx`, south `wdw`, west `xw`, east `xw`; on the ground storey, origin on cell 1, 0, turned 0 |
| `living_room` | Room | The living room, three cells wide and two deep: the 1970s wall unit with the portable television in its niche, the sewing machine and the pendulum clock beside it, the sofa against the front wall under its wall carpet, the coffee table on the rug, the armchair, the radio-cassette on its table. Lived in: the lamp on, the television on. Abandoned: the sofa under a dust sheet, the lamp dark, and the television on by itself. | `wall_unit`, `tv_portable`, `sewing_machine`, `clock_wall`, `sofa`, `wall_rug`, `rug`, `coffee_table`, `armchair`, `newspapers`, `tv_table`, `radio_cassette`, `lamp_ceiling` | 2 lived, 1 abandoned | 3 x 2 cells, two storeys (its lamp hangs from the upper floor), door in column 0, windows north `xxx`, south `dxw`, west `xw`, east `xw`; on the ground storey, origin on cell 1, 0, turned 0 |
| `night_they_left` | Floor | The street on the night the village was left: the handcart loaded with sacks and a churn, two suitcases, the checked bag, belongings tied in a sheet, the pram, a map of the valley dropped in the road. Abandoned, years later: the cart holds what the family could not take, a suitcase lies open in the road, the bundle spilled, the pram tipped on three wheels. | `handcart`, `suitcase` x2, `bag_checked`, `bundle_sheet`, `pram`, `village_map` | 0 | anywhere (outdoors or a floor setup) |
| `open_grave` | Floor | A corner of the village cemetery: a grave dug and waiting, two boards across it and the earth heaped beside, between two fresh mounds with their markers, a lit grave lantern and a vase of flowers, the pickaxe left on the heap. Abandoned: burst open from below, the boards snapped, a coffin's lid splintered up out of the dark; the mounds sunk and overgrown. | `grave_open`, `grave_mound` x2, `grave_vase`, `pickaxe`, `grave_lantern` | 1 lived, 0 abandoned | anywhere (outdoors or a floor setup) |
| `shop` | Room | The village grocery, three cells wide and two deep: the wall shelving of goods and the bread rack behind the counter, the price board, the counter with its till, scale and jar of sweets (honey and a smoked sausage to take), the ice cream freezer, a crate of bottles and the sacks of flour and sugar. Lived in: the lamp on, the freezer humming. Abandoned: the shelves looted, the bread gone green, the freezer dead, a pane of the counter broken. | `shelving_shop`, `bread_rack`, `price_board`, `shop_counter`, `cash_register`, `sweets_jar`, `scale_counter`, `honey_jar`, `sausage_ring`, `crate_bottles`, `sacks_paper`, `freezer_chest`, `lamp_ceiling` | 2 lived, 0 abandoned | 3 x 2 cells, two storeys (its lamp hangs from the upper floor), door in column 1, windows north `xxx`, south `wdw`, west `xw`, east `xx`; on the ground storey, origin on cell 1, 0, turned 0 |
| `tomb` | Floor | A long stone chest tomb on its plinth in the cemetery, a grave lantern lit at its foot between two vases. Its lid takes a long push. Abandoned: moss and lichen, the lid broken in two and half of it fallen to the ground, the dark inside, and the lantern still lit. | `grave_lantern`, `grave_vase` x2, `tomb_chest` | 1 | anywhere (outdoors or a floor setup) |
| `wake` | Room | The coffin laid out at home, three cells wide and two deep: the coffin on its trestles in the middle of the room, the neighbours' chairs along the walls, a grave lantern lit at its head on a stool, the clock on the wall, the table with the mourners' supper. Lived in: the coffin shut on the dead under the shroud, the lantern lit. Abandoned: the lid pushed askew across its head, the coffin empty. | `trestles`, `chair_kitchen` x5, `stool`, `clock_wall`, `table_kitchen`, `place_setting`, `coffin`, `body_shrouded`, `grave_lantern` | 1 lived, 0 abandoned | 3 x 2 cells, one storey, door in column 1, windows north `xxx`, south `wdw`, west `xw`, east `xw`; on the ground storey, origin on cell 1, 0, turned 0 |
| `washing_yard` | Floor | A house's back yard: the washing line with sheets and shirts pegged out on its front line, swaying, the zinc washtub and the clothes airer, the swing under its frame, a bicycle on its stand, a gas cylinder. Abandoned: the laundry grey and torn and still swaying, the back line snapped, the swing moving by itself, the bicycle on its side. | `washing_line`, `laundry_sheets`, `laundry_shirts`, `washtub`, `clothes_airer`, `swing_frame`, `swing_seat`, `bicycle`, `gas_cylinder` | 0 | anywhere (outdoors or a floor setup) |

### The village kit's ready houses furnished

Godot scenes, GLB files (`GLB/setups/kit_<house>__lived.glb` and `__abandoned.glb`, with their lights) and Blender collections, both sides, each in its house's own space: the origin the middle of the house's footprint on the ground, its front door facing +Z, the origin of the kit's own `GLB/ready/<house>.glb`, so a house and its furnishing go in at the same place and turn. The props' places are also in `KitHouses.json`, beside the Catalog in every zip (the same as the Godot project's `data/kit_houses.json`: each prop's file, place and turn on each side).

| Ready house | Furnishing | What it is | Items | Lights |
|---|---|---|---|---|
| `abandoned` | `kit_abandoned` | Cordatix PSX Horror Village's small rendered house (one room, windows on every side) as its last old owner kept it: the range and the dresser against the back wall either side of the window, the table with two chairs, the chest of drawers under a side window and the washstand between them, the washtub, the log basket. Lived in: the fire in the range. Abandoned: the range cold, the plates fallen, the drawers pulled out. | `pot_enamel`, `dresser_kitchen`, `jars_preserves`, `table_kitchen`, `place_setting`, `chair_kitchen` x2, `chest_drawers`, `washstand`, `log_basket`, `washtub`, `newspapers`, `range_kitchen` | 1 lived, 0 abandoned |
| `barn` | `kit_barn` | Cordatix PSX Horror Village's barn, its ground floor behind the wide doors: the handcart against the end wall, the tool rack and the bolt cutters under it (the cellars' padlocks want them), the wheelbarrow, the sawhorse with its log, the milk churns, the chicken coop, the hay rake and the pitchfork on the flags. Lived in: the lamp on. Abandoned: the churns on their side, the coop's door hanging, the tools rusted. | `handcart`, `tool_rack`, `wheelbarrow`, `sawhorse`, `milk_churn` x2, `chicken_coop`, `rake_hay`, `pitchfork`, `bolt_cutters`, `lamp_ceiling` | 1 lived, 0 abandoned |
| `cottage` | `kit_cottage` | Cordatix PSX Horror Village's stone cottage (one room, the fireplace on its west wall) as a family lived in it: the painted dresser and the range against the back wall either side of the window, the stone sink by the range, supper on the table, the armchair at the fire, the wardrobe, the cellar hatch. Lived in: the fire in the range. Abandoned: the range cold, the plates fallen, the hatch's padlock still on. | `dresser_kitchen`, `coffee_grinder`, `jars_preserves`, `kettle`, `sink_kitchen`, `bread_bin`, `log_basket`, `table_kitchen`, `place_setting`, `bread_loaf`, `chair_kitchen` x2, `stool`, `cellar_hatch`, `armchair`, `newspapers`, `wardrobe`, `bucket_enamel`, `range_kitchen` | 1 lived, 0 abandoned |
| `grocery` | `kit_grocery` | Cordatix PSX Horror Village's grocery, its ground floor: the counter with its till, scale and jar of sweets across the shop (honey and a smoked sausage to take), the bread rack and the price board on the end wall, the ice cream freezer under the end wall's window, sacks and a crate of bottles under the shop window, and the store room behind the inside wall (sacks of flour and sugar, flour bags, a crate of bottles). Lived in: the lamp on, the freezer humming. Abandoned: the bread gone green, the freezer dead, a pane of the counter broken. | `shop_counter`, `cash_register`, `sweets_jar`, `scale_counter`, `honey_jar`, `sausage_ring`, `bread_rack`, `price_board`, `bottle_milk`, `sacks_paper` x2, `crate_bottles` x2, `flour_bag`, `freezer_chest`, `lamp_ceiling` | 2 lived, 0 abandoned |
| `hall` | `kit_hall` | Cordatix PSX Horror Village's village hall (2.0), the night the village was told to leave: a block of folding chairs facing the stage with aisles down both sides, the top table before the stage with the meeting's papers, the lectern at its end, the roll of honour on the wall over the stage, the upright piano by the stage, the village radio's desk and the stacked chairs on the west wall, the coats on their hooks by the stage, the iron stove, the wall clock and the tea table on the east side. Lived in: the stove lit, the radio's dials glowing. Abandoned: years later, the chairs knocked over and the stack fallen, the table down at one end, the papers on the floor, the stove cold. | `table_trestle`, `lectern`, `honour_board`, `piano_upright`, `radio_desk`, `chair_stack`, `stove_hall`, `coat_hooks`, `clock_wall`, `table_kitchen`, `kettle`, `glasses_tray`, `meeting_papers`, `chair_folding` x18 | 1 lived, 0 abandoned |
| `house_balcony` | `kit_house_balcony` | Cordatix PSX Horror Village's stone house with the balcony, its ground floor: the kitchen inside the front door (the range and the dresser against the end wall, the sink against the inside wall, the table and chairs) and the front room behind the inside wall by the fireplace (the sofa under the front window, the armchair at the fire, the coffee table, the radio-cassette on its table, the clock). Lived in: the lamps on, the fire in the range. Abandoned: the sofa under a dust sheet, the range cold. | `pot_enamel`, `dresser_kitchen`, `coffee_grinder`, `sink_kitchen`, `bread_bin`, `table_kitchen`, `place_setting`, `bread_loaf`, `chair_kitchen` x2, `bucket_enamel`, `sofa`, `coffee_table`, `armchair`, `tv_table`, `radio_cassette`, `clock_wall`, `plant_pot`, `range_kitchen`, `lamp_ceiling` x2 | 3 lived, 0 abandoned |
| `house_render` | `kit_house_render` | Cordatix PSX Horror Village's rendered house, its ground floor: the front room by the fireplace (the armchair at the fire, the coffee table, the television on its table, the clock, the sewing machine) and the kitchen behind the inside wall (the range and the dresser against the end wall, the sink against the inside wall, the table set for two). Lived in: the lamps on, the fire in the range, the television on. Abandoned: the rooms dark, the range cold, the television on by itself. | `armchair`, `coffee_table`, `tv_table`, `tv_portable`, `clock_wall`, `sewing_machine`, `kettle`, `dresser_kitchen`, `jars_preserves`, `sink_kitchen`, `bread_bin`, `table_kitchen`, `place_setting`, `jar_preserves`, `chair_kitchen` x2, `lamp_ceiling` x2, `range_kitchen` | 4 lived, 1 abandoned |
| `inn` | `kit_inn` | Cordatix PSX Horror Village's inn (2.0), its ground floor: the taproom. The bar counter across the north-east with the beer tap, the guest book and a tray of glasses on it, three stools before it, the back bar of bottles against the north wall behind it, two kegs in the corner under the window, the tall green tiled stove in the north-west corner by the stair's foot, two tables with their benches under the long taproom windows, a third table in the middle, the jukebox against the east wall, the coats on their hooks by the door, two lamps over the tables. Lived in: the stove lit, the jukebox glowing, the lamps on. Abandoned: years after the inn's fire: everything charred, the stove cold, stools and a bench knocked over. | `back_bar`, `bar_counter`, `beer_tap`, `guest_book`, `glasses_tray`, `beer_keg` x2, `stove_tiled`, `table_inn` x3, `bench_inn` x5, `jukebox`, `coat_hooks`, `bar_stool` x3, `lamp_ceiling` x3 | 4 lived, 0 abandoned |
| `inn` | `kit_inn_upstairs` | Cordatix PSX Horror Village's inn (2.0), its upper floor: a guest's room under the roof: the bed against the east wall, the washstand beside it, the wardrobe in the south-east corner, a chest of drawers by the west wall, a suitcase on the floor, a rug. Abandoned: years after the inn's fire, the floor broken through in the middle. | `bed_wood`, `wardrobe`, `chest_drawers`, `rug`, `suitcase` | 0 |
| `longhouse` | `kit_longhouse` | Cordatix PSX Horror Village's long farmhouse (2.0), one storey under shingles: west of its inside wall the kitchen round the fireplace (the dresser with the coffee grinder and the jars, the table laid for supper with its chairs, the range, the sink, a log basket), east of it the bedroom (the bed and a rug, the wardrobe and a suitcase, the chest of drawers, the washstand and a chair). Lived in: the fire in the range. Abandoned: years later. | `dresser_kitchen`, `coffee_grinder`, `jars_preserves`, `sink_kitchen`, `table_kitchen`, `place_setting`, `bread_loaf`, `chair_kitchen` x3, `log_basket`, `bed_wood`, `rug`, `wardrobe`, `suitcase`, `chest_drawers`, `washstand`, `range_kitchen` | 1 lived, 0 abandoned |
| `mill_house` | `kit_mill_house` | Cordatix PSX Horror Village's mill house, its ground floor, one room under the stair: the fireplace with the rug and the coffee table before it, the armchair, the television on its table, the range, the sink and the dresser against the east wall, the table with three chairs. Lived in: the lamps on, the fire in the range, the television on. Abandoned: the range cold, the plates fallen, the television on by itself. | `rug`, `coffee_table`, `armchair`, `tv_table`, `tv_portable`, `clock_wall`, `kettle`, `sink_kitchen`, `bread_bin`, `dresser_kitchen`, `table_kitchen`, `place_setting`, `jar_preserves`, `chair_kitchen` x3, `range_kitchen`, `lamp_ceiling` x2 | 4 lived, 1 abandoned |

### Tests

Before it ships, the pack's own tests check, in Godot 4.3 and 4.7.2: every variant's model (both sides paired, standing on the floor within 1 mm or flush on its wall, its collision inside the model, its triangle budget); every texture (at most 256 px and 64 colours, no texel too dark or too bright); each zip as a buyer unpacks it; the Godot project imported with no error; every scene, pickup and lock (each taken or opened, on both sides); the fire's flicker within 3 bright flashes a second; every setup on both sides in its house, and every furnishing in its ready house (nothing through a wall, a window, the stair, the fireplace, a door's swing or another prop); the GLB, FBX and OBJ files (each furnishing's GLB at its KitHouses.json places, no absolute path in any of them); and the props in one project with Cordatix PSX Horror Village Textures and Cordatix PSX Horror Props.

## Try it free

The Cordatix PSX Horror Free Sampler (https://cordatix.itch.io/haunted-psx-free-sampler) has a small stone house's pieces and the road tile in their finishes and the empty village's script of the pack's devlog; also six of the props in both their sides (a kitchen table, a kitchen chair, a portable television, a kettle, a jar of plums and a loaf) and the house switch of 1.1's devlog; with the other PSX Horror packs' free picks.

## The PSX Horror world

Made to the same scale, palette and Godot setup as the other Cordatix PSX Horror packs, sharing their `res://cordatix/shared/` folder. Cordatix PSX Horror Village Textures re-finishes the kit's houses, the inn and the hall among them, in the same two sides as the props, lived in and abandoned:

- PSX Horror Forest: https://cordatix.itch.io/cordatix-psx-horror-forest
- Cordatix PSX Horror Village Textures: https://cordatix.itch.io/cordatix-psx-horror-village-textures
- PSX Horror Villagers: https://cordatix.itch.io/psx-horror-villagers
- PSX Horror Spaces: https://cordatix.itch.io/haunted-psx-spaces
- PSX Horror Monsters: https://cordatix.itch.io/haunted-psx-monsters
- PSX Horror Bosses: https://cordatix.itch.io/cordatix-psx-horror-bosses
- PSX Horror Swarms: https://cordatix.itch.io/cordatix-psx-horror-swarms
- Cordatix PSX Horror Props: https://cordatix.itch.io/haunted-psx-props
- PSX Horror Interior Textures: https://cordatix.itch.io/haunted-psx-interior-textures

Every paid Cordatix pack, present and future, is in the Cordatix PSX Mega Pack: https://cordatix.itch.io/cordatix-psx-mega-pack

## License

See `LICENSE.txt`: use in unlimited personal and commercial projects; edit freely; do not resell or redistribute the assets themselves; credit appreciated but not required. The textures, models and code were made with AI assistance.

Used this pack in your game? A rating helps other developers find it: https://cordatix.itch.io/cordatix-psx-horror-village/rate

## Versions

- 1.0 (2026-11-01): First release.
- 1.1 (2026-11-02): The village's props: 107 props, every one lived in and abandoned, their setups, the ready houses furnished.
- 2.0 (2026-11-16): The village's centre: The Vrana Inn (the builder's preset inn, burnt inside), the village hall with its bell turret, stopped clock and swinging bell (preset hall, CordatixVillageBell), the six o'clock bus, a tractor and a small car, lived in and abandoned; the street and the yards filled out (a phone box, a post box, a street bin, a milk stand, a garden shed, an outhouse, garden beds, the mill stream's bend and stone footbridge, walnut, plum and poplar trees, burdock); the builder's decay for years of neglect; three new ready houses (the inn, the hall, the longhouse): 50 new kit pieces and 31 new props.
