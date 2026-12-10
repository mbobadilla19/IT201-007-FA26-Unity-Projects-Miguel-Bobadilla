# PSX Bystanders NPC Pack: Bonus - Villagers

The bonus in PSX Bystanders NPC Pack (https://cordatix.itch.io/psx-bystanders-npc-pack): eight villagers and two dogs of a 1990s mountain village on the night it was evacuated, rigged and animated for PS1-style horror games in Godot 4, Unity, Unreal and Blender; use them in any personal or commercial project. By day they are Bystanders, by night they hunt: the living half go about their evening on PSX Bystanders' NPC layer and turn when the dark comes, the dead half wait where the night killed them. PSX Bystanders NPC Pack's own people never turn: children and teenagers never, and its adults only if you build a villager of them. By Cordatix.

- **8 villagers** (4 living, 4 dead) **and 2 dogs**, 1,968-2,436 triangles a villager with what it carries (990 a dog); two looks each on one model and one UV layout: *that night* and *after* (weeks on: frost and snow, ash, ice); 256 x 256 textures, at most 64 colours, nearest filtering, emission maps for what glows
- **The night's clips at 30 fps:** the ten of Cordatix PSX Horror Monsters' enemies (Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special) with their events, the roles' own (a light raised, a whistle, a flare pistol's Aim, its Shoot) and, for the living, Turn; by day the living play PSX Bystanders' clips, 21 to 28 each by what their hands hold (as Day_<name> in the files)
- **One skeleton for the people:** PSX Bystanders' 28 bones, the same names: their clips play on the villagers and the villagers' on them (tested both ways in Godot 4.3 and 4.7.2); 1.60-1.97 m tall, every one through a 1.0 x 2.1 m door; the dogs on a four-legged rig
- **Godot 4.3+:** every villager a ready scene: the living with a day body (PSX Bystanders' NPC layer) and a night body (Cordatix PSX Horror Monsters' enemy script, unchanged) that takes over in the same pose when `CordatixVillageNight` turns dark; the dead and the dogs on the enemy script (patrol, wander, stand or ambush; the caller's whistle wakes the dogs; the road worker's signal flare; the lamplighter's lantern hangs and swings from his hand); `demo/minimal.tscn`, the smallest scene that runs them ("Hook it up" below)
- **The demo, a night in Ostrel:** dusk, then the dark; with Cordatix PSX Horror Village in the same project it is that whole village with everyone in their place, without it a corner of the village built of the free PSX Horror sampler's village pieces (they come with this download)
- Formats: GLB and FBX (Unity, Unreal) with every clip, each mesh alone as FBX too, OBJ + MTL (each look in the Idle pose), Data (every clip's length, speed and events, the enemy numbers; CSV and JSON) and a Blender file a villager
- Metres, +Y up, the origin on the floor between the feet; every villager faces +Z in GLB, FBX and OBJ (in Godot, -Z: its scene turns it)

## The villagers

| Villager | Half | Place | Role | Height | Triangles (that night / after) | Carries | Walk / Run (m/s) |
|---|---|---|---|---|---|---|---|
| Lampman | living | Ostrel's lamps | light patrol | 1.80 m | 2,236 / 2,236 | Lantern | 1.0 / 2.5 |
| Mrs Sykora | living | the grocery's upstairs window | ambusher and stalker | 1.60 m | 1,968 / 1,968 | - | 1.2 / 3.0 |
| Ploughman | living | the snowplough on the Verno road | melee (fast) | 1.88 m | 2,436 / 2,436 | Shovel | 1.1 / 3.0 |
| Road worker | living | the roadblock on the Verno road | ranged (flares) | 1.82 m | 2,022 / 2,022 | FlarePistol | 1.1 / 2.8 |
| Kroupa | dead | Vodnik Mill | brute | 1.97 m | 2,435 / 2,435 | Chain | 0.8 / 1.8 |
| Sykora | dead | Sykora's Grocery | melee (slow, heavy) | 1.74 m | 2,319 / 2,319 | - | 0.7 / 1.6 |
| Mrs Vrana | dead | The Vrana Inn | caller | 1.68 m | 2,142 / 2,142 | Poker | 0.8 / 1.9 |
| Bus driver | dead | the six o'clock bus stop | ambusher | 1.78 m | 2,308 / 2,308 | - | 0.9 / 3.0 |
| Yard Dog (Black) | | the inn's yard | the caller's pack | 0.86 m | 990 / 990 | - | 1.4 / 5.0 |
| Yard Dog (Tan) | | the inn's yard | the caller's pack | 0.82 m | 990 / 990 | - | 1.4 / 5.0 |

In Godot, beyond the enemy script's patrol, chase and two attacks:

- **Lampman:** carries its own light
- **Mrs Sykora:** waits still in its place, on the first frame of Emerge, until you come near; slips back to where it waited when you look away (the scene's rehide_after)
- **Road worker:** fires a signal flare at you from range
- **Mrs Vrana:** its call brings the others within 26 m to where it saw you
- **Bus driver:** waits still in its place, on the first frame of Emerge, until you come near

The Catalog lists every look and what it carries with its triangles, textures, speeds, reach, hit points, damage and every clip's event times; Data/ has the same as CSV and JSON. In every format the body's mesh is named after the villager's look (`That night`), what it carries after itself (`Lantern`), the skeleton after the villager.

## By day, by night

The living villagers have two bodies on one skeleton. By day (dusk) the day body is one of PSX Bystanders' people: it stands, wanders, waits, talks, looks at the player, starts and flees, on PSX Bystanders' own NPC layer (its scripts come with this pack, byte for byte as PSX Bystanders NPC Pack 2.0 ships them). When the village turns dark (`CordatixVillageNight.darkness` passes `turn_at`), the day body plays Turn and on its last frame the night body takes its place in the same pose and hunts. When the light comes back and it is not after anyone, the day body steps back in where it stands. A villager whose day body is under 18 never turns (`CordatixVillager.MINOR_AGE`): PSX Bystanders' children and teenagers are never enemies and never harmed, in the dark and with `always_night` too; the night is for adults only.

The dead have only a night body. Until the dark they wait where the night killed them (an ambusher holds the first frame of Emerge: crouched in the millrace, frozen stiff, bent double in the ashes, seated on the bench); in the dark they wake when you come near.

## The clips

Every clip is keyed every frame at 30 fps and baked to each villager's own skeleton. Walk and Run play in place with their speeds (the planted feet hold still at that speed); the one-shots start and end on Idle's stance; a Death ends on the floor and holds. The events' names are the enemy script's: `hit` (reach, height, width, damage), `grab`, `swing`, `scream`, `alarm`, `spit` (the flare), `light`, `snuff`, `hurt`, `fall`, and `step_l` / `step_r` on each heel strike (the Godot layer names the ground under the foot).

| Villager | The night's clips | Their own |
|---|---|---|
| Lampman | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | LanternRaise, Turn |
| Mrs Sykora | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | Turn |
| Ploughman | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | Turn |
| Road worker | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | Aim, Shoot, Turn |
| Kroupa | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | - |
| Sykora | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | - |
| Mrs Vrana | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | Whistle |
| Bus driver | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | - |
| Yard Dog (Black) | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | - |
| Yard Dog (Tan) | Idle, Walk, Run, Attack, Attack2, Hit, Scream, Death, Emerge, Special | - |

By day the living play PSX Bystanders' clips but its phone ones (1994): in the files `Day_Idle`, `Day_Walk`...; in Godot the day body plays them under their own names. Lampman 25 (not IdleWait, SitType, CounterIdle: what the hands hold would go through a counter or a desk); Mrs Sykora 28; Ploughman 21 (not IdleWait, Talk, Listen, Wave, Point, SitType, CounterIdle: what the hands hold would go through a counter or a desk); Road worker 22 (not Talk, Wave, Point, SitType, CounterIdle, Startle: what the hands hold would go through a counter or a desk).

## Godot 4.3+

Open `Godot/` as a project (or copy its `cordatix/` folder into yours, keeping the paths); the first time, open it with Edit, not Run: Godot imports the models and textures in the editor. Run the project: the demo, a night in Ostrel. WASD walk, Shift run (they hear it), mouse look, F torch, N night / dawn, 1 that night, 2 after, P the PSX look, R back to the start, Esc the closing screen (Rate on itch, Back, Quit).

- `res://cordatix/psx_horror_villagers/villagers/<villager>.tscn`: a ready villager or dog. Put it in a level with a navigation mesh and add one `CordatixVillageNight` node (`scripts/village_night.gd`): its `darkness` (0 day, 1 night) turns the village dark at `turn_at` and light again at `dawn_at`; drive it from your own day and night. With none in the scene, the village is dark.
- The night body is Cordatix PSX Horror Monsters' enemy script (`haunted_psx_monsters/scripts/`, unchanged): set its `mode` (patrol with `patrol_points`, wander in `wander_radius`, stand, ambush with `ambush_range` and `rehide_after`), `sight_range`, `hearing_range`; it hurts the player through `take_damage(amount, from)` and hears `CordatixHauntedMonster.make_noise()`.
- The scenes ship ready: the dead and the dogs wait in ambush (`mode` 3, on Emerge's first frame) where you put them; a living villager whose role is to ambush (Mrs Sykora at her window) ambushes and slips back when you look away (`rehide_after` 4 s); the other living wander. Set `mode` (and `patrol_points`) per scene as your level needs; the demo sets its own.
- The day body is PSX Bystanders' `CordatixBystander` (`psx_bystanders/scripts/`, unchanged): `mode` (stay, a spot, wander), `spot`/`spots` (`CordatixBystanderSpot`), `wander_radius`, `idle_clip`.
- The navigation mesh: agent radius 0.3 m, height 2.0 m, max climb 0.3 m, cells 0.1 m (the project's map cells are 0.1 m: a mesh baked with these settings merges cleanly). Every villager passes a 1.0 x 2.1 m door.
- The lamplighter's lantern hangs from his hand and swings (`scripts/lantern_hang.gd`); where it cannot hang (his Death, the lantern on the floor beside his hand) the rigid copy in his files shows.
- Mrs Vrana's whistle (the `alarm` event) wakes every dog and villager within 26 m.
- The road worker's `spit` is the enemy script's projectile, dressed as a signal flare by this pack's night layer (a burning ball, its red light, sparks).
- `set_look("night" | "after")` on a night body, `set_look(1 | 2)` on a day body; `set_psx(true)` for the PSX look.
- The demo lane is built from the free village pieces; own Cordatix PSX Horror Village and the same demo becomes the whole of Ostrel (the pieces are `psx_horror_village/`, byte for byte as Cordatix PSX Horror Village 2.0 ships them). To join them, copy the `cordatix/` folder of Cordatix PSX Horror Village's Godot zip into this pack's `Godot/` folder, letting the folders merge, then open the project and press F5.

## Hook it up

`res://cordatix/psx_horror_villagers/demo/minimal.tscn` is the smallest scene that runs them (`minimal.gd`, about 70 lines: a floor and its navigation mesh, the darkness, a player, a living villager and a dead one; N night, M day; every signal printed): copy it.

- **The player** is any node in the group `player`: the villagers see it, hear it, chase it on the navigation mesh and hurt it through its `take_damage(amount, source)`.
- **Your weapon** calls `take_damage(amount, source)` on what it hits: a living villager's root (or either of its bodies), a dead villager or a dog. By night it is hurt (`hurt(amount)`, then `died` and its Death on the floor); by day a living villager flees.
- **A living villager** is a `CordatixVillager` root with two bodies, `.day` (`CordatixVillagerDay`) and `.night` (`CordatixVillagerNight`); its signal `turned(night)`. **A dead villager or a dog** is the body itself (`CordatixVillagerNight`).
- **Signals on a night body:** `noticed(target)`, `lost_target`, `attacked(target, damage)`, `hurt(amount)`, `died`, and `monster_event(name, data)` for every event on its clips (`step_l`, `step_r`, `swing`, `hit`, `scream`...): hang your sounds and your camera on them. A day body sends `bystander_event(name, data)` and PSX Bystanders' signals (`noticed_player`, `startled`, `fled`...).
- **Switches:** `ai_enabled` (off, a night body plays only what it is told), `hide_again()` (an ambusher back to its place), `max_hp`, `damage_scale`, `mode`.
- **In a project of your own:** copy `cordatix/` whole and take two settings from this project: the navigation map's cells of 0.1 m (`navigation/3d/default_cell_size` and `default_cell_height`) and the light limits (`rendering/limits/opengl/max_renderable_lights` 64, `max_lights_per_object` 32): with Godot's 32 and 8, lanterns, lamps and windows drop in and out.

## In your PSX Bystanders NPC Pack project

This bonus is its own Godot project and runs alone. To have the villagers in the project of PSX Bystanders NPC Pack (2.0), copy this download's `Godot/cordatix/` folder into that project's folder, letting the folders merge; never copy `project.godot` (that project keeps its own). Nothing of the project changes: the files the two share (PSX Bystanders' NPC layer in `psx_bystanders/scripts/` and `shared/`) are byte for byte the same in both. The same holds for Cordatix PSX Horror Monsters 2.0 (`haunted_psx_monsters/scripts/`) and Cordatix PSX Horror Village 2.0 (`psx_horror_village/`): copy the bonus in after them or before, the files are the same. Then take the two settings above (the navigation cells and the light limits) and reimport once.

## Unity, Unreal, Blender

GLB and FBX carry the skinned villager with every clip by name; what it carries is its own mesh on its hand bone. The behaviour (who patrols, who waits, when they turn, the reach and damage of each blow) is Godot's: rebuild it from the Catalog and Data/ (each clip's speed and events with their times; the enemy numbers in Data/enemies.json).

- Unity: import the FBX; the clips come in by name. FBX carries no loop flags and no events: loop the clips Data/ marks `loop` and place your events from Data/events.csv. The looks are two textures on one UV layout: swap the material.
- Unreal: import the FBX with its skeleton; the meshes alone are in FBX/Meshes/ when you want them without clips.
- The living carry their day clips too (`Day_Idle`, `Day_Walk`...): a living villager's FBX is the larger for them.
- The lamplighter's lantern is rigid on his hand in every file (in Godot a script hangs it upright and swings it): hang it with a constraint of your own, or keep it rigid.
- OBJ: each look as a still mesh in the Idle pose (no skeleton, no clips).
- Blender: a .blend a villager with both looks and what it carries, every clip an action.

## The downloads

Every download unzips into the same folder; README, LICENSE and Catalog are the same in each.

- `Cordatix_PSXBystanders_Bonus_Villagers_v1.1.zip`: start here: the Godot project (the villagers, their scripts and the demo)
- `Cordatix_PSXBystanders_Bonus_Villagers_v1.1_GLB_OBJ.zip`: GLB (every clip; that night and after a file each), Data/, and OBJ + MTL + PNG, each look in the Idle pose
- `Cordatix_PSXBystanders_Bonus_Villagers_v1.1_FBX_1.zip`: FBX (Unity, Unreal): a file a villager with every clip, its meshes alone in Meshes/: lampman, mrs_sykora, ploughman, road_worker, kroupa, sykora
- `Cordatix_PSXBystanders_Bonus_Villagers_v1.1_FBX_2.zip`: FBX (Unity, Unreal): a file a villager with every clip, its meshes alone in Meshes/: mrs_vrana, bus_driver, yard_dog_a, yard_dog_b
- `Cordatix_PSXBystanders_Bonus_Villagers_v1.1_Blender_1.zip`: Blender: a .blend a villager: lampman, mrs_sykora, ploughman, road_worker, kroupa, sykora, mrs_vrana, bus_driver, yard_dog_a
- `Cordatix_PSXBystanders_Bonus_Villagers_v1.1_Blender_2.zip`: Blender: a .blend a villager: yard_dog_b

## Works with

- PSX Bystanders NPC Pack: the pack this bonus comes with; the same 28-bone skeleton, its people and clips work with the villagers (https://cordatix.itch.io/psx-bystanders-npc-pack).
- Cordatix PSX Horror Village: the village these people lived in; the demo uses it when it is in the project (https://cordatix.itch.io/cordatix-psx-horror-village).
- Cordatix PSX Mega Pack: every Cordatix pack, PSX Bystanders NPC Pack and this bonus too (https://cordatix.itch.io/cordatix-psx-mega-pack).

## Changes

- 1.1: first release.

## License

Use in unlimited personal and commercial projects. Edit freely. Do not resell or redistribute the assets themselves. Credit appreciated but not required (LICENSE.txt).

---

Used this pack in your game? A rating helps other developers find it: https://cordatix.itch.io/psx-bystanders-npc-pack/rate
