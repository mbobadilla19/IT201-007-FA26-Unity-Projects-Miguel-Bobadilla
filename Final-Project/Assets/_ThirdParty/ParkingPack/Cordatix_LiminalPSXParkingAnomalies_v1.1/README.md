# Liminal PSX Parking Anomalies v1.1

A PS1-style kit for anomaly games: one level of a multi-storey car park at 3 a.m. that repeats, 43 anomalies to put on it and the loop game that runs them. It comes as a Godot 4.3+ project you can play, and as models for Unity, Unreal and Blender (GLB, FBX, OBJ, .blend); use it in your commercial games.

The ramps are shuttered for the night, so the player walks down the stairs, level by level, and every level is the same level. If anything on it is not as it should be, they go back the way they came; if all is well, they walk on to the far stairs. A right choice takes them a level lower, a wrong one back to the top, and the ground (G) is the way out. The level's number on every column's band, on the LEVEL panels by the stair doors and on the hanging LEVEL sign is the counter.

## What's inside

- **The car park:** an L-shaped level, its first leg 30 m long with leg B turning off it for 10 m more: open sides with parapets over a night city, 20 bays with six parked cars, columns and beams, a sprinkler main, 22 fluorescent battens, a shuttered ramp, a pay machine, a help point, fire points, CCTV and a convex mirror, and two identical stairwells, six storeys each. 66 pieces, props and cars in 89 states, 2 to 1,634 triangles each, 93 textures at 64 px/m (the signs' and plates' faces 128), nearest filtered, in indexed colour but for eleven soft decals whose edges fade (RGBA).
- **The cars:** 1990s cars of our own design (no make, badge or real model), four bodies in 18 paints, each with the driver's door and the boot lid on their hinges, lamps that switch on and off, glass you see the cabin through and invented number plates.
- **43 anomalies:** 17 subtle, 22 noticeable and 4 obvious; 37 set when the level is dressed, 5 that change as the player walks the level (only where nobody sees, or slowly) and 1 that can catch the player. By family: signs and numbers 5, light 6, cars 11, objects 8, space 7, people and traces 6.
- **People:** the car park attendant, the figure behind a column, the man in the car and the woman with keys (four figures), rigged, with their clips. No one ever comes nearer to the player.
- **The loop game in Godot 4:** the level, the draw, the choice at the stairs, the invisible move between levels, the counter, saves; a playable demo run and a showcase of every anomaly.
- **For other engines:** every piece, prop, car and person as GLB, FBX and OBJ, the whole level assembled and its layout, the counter's glyph tables, every anomaly's changes as a table, and the loop in pseudo-code (below).

## Downloads

Every download unzips into the same folder; README, LICENSE and Catalog are the same in each.

- `Cordatix_LiminalPSXParkingAnomalies_v1.1.zip`: start here: the Godot project (the level, the loop, every anomaly, the demo run and the showcase) and Anomalies.csv
- `Cordatix_LiminalPSXParkingAnomalies_v1.1_Models.zip`: GLB, FBX and OBJ (every piece, prop and car in each of its states, the cars' lit lamps, the people), the level assembled and its layout, the counter's glyphs and the people's events
- `Cordatix_LiminalPSXParkingAnomalies_v1.1_Blender.zip`: the Blender asset library and a .blend per person

## Godot 4 (start here)

1. Open `Godot/project.godot` in Godot 4.3 or newer (the Compatibility renderer).
2. Press F5: the demo run starts on the stairwell's landing above level 6. WASD to walk, the mouse to look, Shift to run, F for the flashlight, P turns the PSX look off and on, R starts over, Esc frees the mouse. Read the notice on the landing.
3. `res://cordatix/liminal_psx_parking_anomalies/demo/showcase.tscn`: the clean level and every anomaly on a button, on level 4. Pick one and walk the level to find it; Esc frees the mouse for the buttons, N and B step through them, R puts you back on the landing.

The demo's settings are on its root node (`demo/run.gd`): `show_missed` (default `false`) names what the player missed after a wrong choice; `restart_after_escape` (default `5.0` s) is the pause on the ground before a new run (0: no new run, the player stays on the ground, for an ending of your own); `restart_after_catch` (default `2.0` s) is the fade to black after the dark catches the player (its Loop has `reset_on_catch` off, so the demo plays its own ending and then calls `restart()`).

## How the loop works

The level lies between two stairwells built alike: StairsBack, where the player came in, and StairsOn, at the far end of leg B. Each stairwell is a stack of identical storeys, two flights of stairs to a storey. One flight down from the deck (or up), on the turning landing, out of sight of the level and with both stairwell doors shut, the loop moves the player into StairsBack one flight above the deck (below it, if they climbed), so they come down to the same level again. Every storey of a stairwell looks the same, so the move cannot be seen; the player keeps their speed and their view. Going on through StairsOn is right on a clean level, going back through StairsBack is right when the level has an anomaly; only a player who has stood on the deck (or looked into the level from StairsBack's landing) can choose, and nothing happens before a run has begun.

```
start:   level = START (6); dress(level, clean)           # the first level is always clean
         put the player on StairsBack's turning landing, one flight up, facing down

every physics frame (once a run has begun):
    b = the player's feet in StairsBack's frame  # a stairwell's origin: the middle of its doorway, on the deck
    if not armed and (the player's feet are on the deck
                      or they stand in StairsBack's storey on the deck's level, -0.6 < b.y < 1.0,
                      while its door is open: they see the level):
        armed = true
    for S in (StairsBack, StairsOn):
        p = the player's feet in S's frame
        inside S: -1.9 <= p.x <= 1.9 and 0.1 <= p.z <= 5.3   # its storeys' footprint, behind the door
        if armed and p is inside S and |p.y| >= 1.25 and both stairwell doors are shut:
            move = StairsBack * translate(0, p.y < 0 ? +3 : -3, 0) * inverse(S)
            player.transform = move * player.transform; player.velocity = move.basis * player.velocity
            armed = false
            right = (S == StairsOn) == (no anomaly on this level)
            if right: level -= 1; if level == GOAL (0, the ground): dress(0, clean); escaped
                      else dress(level, draw())
            else:     level = START; dress(level, clean)

dress(n, anomaly):   undo the level's anomaly; write n on the columns, the LEVEL panels and the hanging
                     sign (the ground: G); apply the new anomaly (its states, its props, its live behaviour)
draw():              clean by chance (30%); else an anomaly allowed here, never one
                     shown before until every allowed one has come (the pool then starts again, but
                     not with the last one shown), picked by its weight times its tier's ramp
allowed(a, n):       a.weight > 0 and n <= a.from_floor and n <= START - a.below_start (and live or danger
                     ones only when they are on)
ramp(tier, n):       t = (START - n) / (START - GOAL - 1), clamped 0..1; obvious lerp(2, 0.5, t), subtle
                     lerp(0.15, 1.5, t), noticeable 1
```

A danger anomaly that reaches the player starts the run over (or waits for the game's own ending). The move is a pair of markers: any two places that look the same, a storey apart.

## The anomalies

Tier: how easy it is to notice from the walk. Each one changes at least its tier's pixels of a 320 x 240 picture there (subtle 40, noticeable 250, obvious 1,500); the subtle ones are for a player who has learnt the level, and some show from only one or two places on the walk. The walk is more than walking ahead: the look round as the player steps out of StairsBack and a look back up each leg are part of it, and some of the subtle ones show only there (a tutorial might say so). `data/anomalies.json` and `Anomalies.csv` list what each one changes, when a live one acts, its draw settings and the events it sends.

| Anomaly | Tier | Kind | Family | What the player sees |
|---|---|---|---|---|
| `columns_level_above` | subtle | static | signs and numbers | Every column's band shows the level above, while the LEVEL panels by the stairs show this one. |
| `column_wrong_level` | subtle | static | signs and numbers | One column's band shows a number that is not this level's. |
| `arrows_point_back` | noticeable | static | signs and numbers | The arrows painted on the aisle point back the way you came. |
| `way_out_points_back` | noticeable | static | signs and numbers | The hanging WAY OUT sign points the other way, its walker turned to face the same way. |
| `column_painted_out` | subtle | static | signs and numbers | One column's number has been painted over. |
| `batten_off` | noticeable | static | light | One fluorescent batten is out. |
| `sodium_light` | obvious | static | light | The whole level is lit sodium orange. |
| `batten_flicker` | noticeable | static | light | One batten burns dim and flickers. |
| `battens_go_dark` | noticeable | danger | light | The far end of leg B is dark, and the battens go out one by one towards you: walk on into the dark and it catches you. |
| `exit_sign_out` | subtle | static | light | The STAIRS box over the far stairs' door has its lamp out. |
| `batten_blue` | subtle | static | light | One batten burns a cold blue among the others. |
| `boot_opens` | subtle | live | cars | A parked car's boot lid stands partly open, its lamp lit; when the player comes near and looks its way, it lifts by itself. |
| `car_headlights_on` | noticeable | static | cars | A parked car's headlights are on, and their light spills over the wall and the bays round its nose. |
| `car_hazards` | noticeable | static | cars | A parked car's four indicators blink as hazard lights, a lit amber lamp at each corner and its glow on the deck. |
| `car_windows_misted` | noticeable | static | cars | A car's windows are misted from the inside, and nobody can be seen in it. |
| `car_across_bays` | subtle | static | cars | A car is parked across the line between two bays. |
| `car_in_aisle` | obvious | static | cars | A car stands in leg B's aisle, along the way, on the bays' side of it. |
| `car_nose_out` | noticeable | static | cars | One car is parked nose out among the cars parked nose in. |
| `cars_twins` | noticeable | static | cars | Two identical cars, the same body, colour and number plate, stand side by side. |
| `car_gone` | noticeable | static | cars | A car is gone from its bay, and only an oil stain is left where its engine stood. |
| `car_door_open` | subtle | static | cars | A car's driver's door stands open, on the bay's side of the car. |
| `car_moved_bay` | noticeable | live | cars | A car with its tail lights lit stands in a bay the clean level leaves empty; once you are past it and it is out of sight, it moves one bay along, away from you. |
| `trolley_in_aisle` | noticeable | static | objects | A shopping trolley stands in leg A's aisle, turned a little off the way. |
| `cones_half_aisle` | noticeable | static | objects | A row of traffic cones across leg B's aisle closes its inner half. |
| `tyre_at_column` | subtle | static | objects | A spare wheel leans against a column of leg A's north row, its tyre on the deck. |
| `help_call_light` | subtle | static | objects | The help point's call lamp is lit amber, as if someone had pressed the button. |
| `extinguisher_on_floor` | subtle | static | objects | The fire extinguisher by the far stairs is off its bracket and lies on the deck under its sign. |
| `oil_pool` | subtle | static | objects | A pool of oil spreads from under the white car at the corner out into the aisle. |
| `mirror_turned` | subtle | static | objects | The convex mirror at the corner is turned to face the column, its yellow back to the aisle. |
| `camera_turned` | noticeable | live | objects | The CCTV camera at the corner glows red from its recording lamp; on leg B, look back and it has turned to face you. |
| `level_longer` | noticeable | static | space | Leg B is one column bay longer: a third column, more bays and the far stairs a column bay further on. |
| `level_mirrored` | obvious | static | space | The near stretch of leg A is mirrored: the open side, the city and the parked cars are on the right. |
| `column_gone` | noticeable | static | space | A column of leg B's open side is gone: the beam above it runs on over an empty place. |
| `extra_column` | noticeable | static | space | An extra column stands in the north row between two columns, where the clean level has an open span. |
| `soffit_lower` | noticeable | static | space | The ceiling comes down towards the far end of leg B: 30 cm lower at the far stairs. |
| `daylight` | obvious | static | space | It is day past the open sides: the city in sunlight under a clear sky, while the car park is lit as at night. |
| `ramp_shutter_up` | noticeable | static | space | The roller shutter of the ramp is up: a lamp lights the ramp's first metres going down into the dark. |
| `man_in_car` | subtle | live | people and traces | A man sits behind the wheel of a parked car, its cabin light on; when you look back after passing him, he has turned round in his seat towards you. |
| `attendant_at_pay_machine` | noticeable | static | people and traces | A car park attendant in a high-visibility vest stands by the pay machine at the back stairs and looks at the stairs' door. |
| `woman_with_keys` | noticeable | static | people and traces | A woman in a camel coat stands by the green van's driver's door at the far end with her car keys in her hand, looking towards the aisle. |
| `figure_behind_column` | subtle | live | people and traces | A man stands by a column at the far end, half behind it as you come near, and looks out; walk on past it, look back, and he is gone. |
| `wet_tyre_tracks` | subtle | static | people and traces | Wet tyre tracks come out from under the ramp's shutter, over its hatching and across the aisle, and end in an empty bay. |
| `handprint_rear_window` | subtle | static | people and traces | The silver car's rear window is filmed with dust, and a hand has been wiped clean through it. |

Notes on some of them:

- `column_wrong_level`: Writes another level's number into Column07's band with `level.numbers.write_column`; `WRONG` in the script gives it by level, never an 8.
- `arrows_point_back`: Turns the four painted arrows (`Level/Markings/Arrow1` to `Arrow4`) half round about their own middles.
- `way_out_points_back`: Hides the hanging WAY OUT sign and hangs `sign_way_out_turned` in its place: an arrow to the left and the walker facing it on the face you walk up to, an arrow to the right on the face seen from behind.
- `column_painted_out`: Blanks Column06's number (`write_column` with a space) and lays a `column_paint_patch` decal, 3 mm off the face, over each of its two faces that carry the number.
- `batten_off`: Switches a batten off with its piece's off state: the tubes dull, the light hidden (`set_lamp`).
- `sodium_light`: Gives every batten's light the street lights' orange and its tubes the sodium-lit tube material (`light_park_tube_sodium`); the lights keep their strength.
- `batten_flicker`: Burns one batten at 0.6 of its energy and dips it in short bursts of two (at most 2 a second), in `_process`; the pattern is fixed.
- `battens_go_dark`: Leg B's two far battens are out; walking on down leg B puts out four more in turn, each fading over 1.4 s (its tube with it). Once the last is out, a player who goes on for 0.4 s more is caught (`loop.catch`); one who turns back never is.
- `exit_sign_out`: Gives the STAIRS box over the far stairs' door its unlit material (`sign_park_exit_dark`).
- `batten_blue`: Gives one batten's light a cold blue and its tubes the blue tube material (`light_park_tube_blue`), at the same strength as the others.
- `car_headlights_on`: The car's own `HeadBeam` is narrow and low and, at a car parked nose in, lights a patch of the wall it faces; a `Wash` light beside it (4.5 m, a warm white) is the spill of a real beam over the bays and the soffit's edge: use both.
- `car_hazards`: The hazards are `car.gd`'s own (`hazards`: all four indicators, 1.5 blinks a second).
- `car_windows_misted`: Every pane of the car takes the `window_park_car_mist` material (a milky film at 72 %); the bodies' `misted` state is the same look as a model.
- `car_across_bays`: Car02 stands 1.3 m along the row and 0.15 m out of its bay, turned 4 degrees, with the bay line under it.
- `car_in_aisle`: The `car_hatchback__silver` prop (solid while shown) stands lengthwise in leg B's aisle with 3.5 m of the aisle free beside it, so the way on stays open.
- `car_nose_out`: The `car_hatchback__navy` prop stands in a bay between two parked cars, turned the other way: its rear tyres at the wheel stop, its front to the aisle.
- `cars_twins`: Two copies of `car_estate__silver` (one body, one paint, one number plate) stand in neighbouring bays.
- `car_gone`: Car06 is hidden with its collision, and a `car_oil_stain` decal lies under where its engine stood.
- `car_door_open`: `door_angle` 75 on the car's script; the door swings into the empty bay beside it, never into the aisle.
- `car_moved_bay`: The `car_estate__beige` prop stands in north bay 3 with `tail_lights` on and moves one bay west (`move`, 8/3 m) once the player is east of x 12.5 and has not seen it for 0.75 s; it stands with its front tyres at the wheel stop in both bays.
- `trolley_in_aisle`: The `shopping_trolley` prop (0.95 m long, 0.6 m wide, solid while shown) stands in the aisle; leave at least 0.9 m of the aisle free beside it so the way stays open.
- `cones_half_aisle`: Five `traffic_cone` props (solid while shown) stand 0.65 m apart from the inner wall to the middle of leg B's aisle; the outer half, about 2.6 m wide, stays open.
- `tyre_at_column`: The `spare_wheel` prop leans back on its tread against Column02's south face, the one leg A's aisle sees: its origin 0.22 m in front of the face, its outer face to +z, between the column's two bays.
- `help_call_light`: Swaps the help point's `light_park_help_off` surface for `light_park_help_on` and shows a small amber light 25 cm out from the lamp.
- `extinguisher_on_floor`: Hides the hung extinguisher (`Level/FireOn/Extinguisher`) and shows the `extinguisher_lying` prop at the foot of the wall under the fire point's sign.
- `oil_pool`: The `oil_pool` decal (2 x 2 m, 4 mm over the deck) lies with its main pool under the car's rear and its tongue running out into the aisle; turn it so the tongue runs to the aisle.
- `mirror_turned`: Turns `Level/Mirror/DomePivot` about +Y to a yaw of 160 degrees (square to the column is 180); set `turned_yaw` for another arm.
- `camera_turned`: Lights a red glow round the camera at the corner; once the player is on leg B (the trigger's box) the camera's head (`HeadPivot`) turns about +Y to face them, only while nobody sees it.
- `soffit_lower`: The lowered ceiling is the piece soffit_drop at the level's origin, under the clean soffit; the fittings that hang from the soffit down there (batten fittings, sprinkler main, the camera's pole, the exit sign) go down with it, the battens' lights stay where they were.
- `daylight`: The sky is two walls of daytime sky (the piece sky_day) over the city bands' top edges, up to 71 m over the deck, and a dome of sky (the piece sky_dome_day, 110 m in radius about the level's middle, at x 13 and z 5.5) behind them, which shows where the bands and the walls end and over them: from anywhere on the deck its farthest point is 135 m off, inside a camera's far plane of 150 m.
- `ramp_shutter_up`: Rolls the shutter up and hangs `ramp_lamp` on the ramp's west wall 2.3 m in behind the shutter, where the corner of the level sees it through the open mouth (its light reaches 3.5 m): the ramp's first 2.7 m are the car park's deck, kerbs, walls and soffit, its far end is dark. The lamp's light has no shadow and reaches the level's soffit just in front of the mouth faintly; in a ramp of your own, keep it as deep or shorten its range.
- `attendant_at_pay_machine`: He stands beside the pay machine, turned to the stairs' door. If you move the machine, move him with it: in Godot the anomaly's Person, Body, Shadow and PersonLight nodes together; elsewhere his rows of `Layout/anomaly_props.csv` (or his node in the extras file).
- `woman_with_keys`: She stands 0.55 m off the van's side at its driver's door. With another car in that bay, move her to its door: in Godot the anomaly's Person, Body, Shadow and PersonLight nodes together; elsewhere her rows of `Layout/anomaly_props.csv` (or her node in the extras file).
- `figure_behind_column`: He goes only after the player has seen him and then walked on into the trigger's box (past the column), and only after 0.75 s out of sight (unseen_delay, with wide_margin of the view counted as in sight): his shadow and his collision go with him.
- `wet_tyre_tracks`: The tracks run from the ramp's mouth to north bay 4 and are cut to those places (decals 4.5 mm off the deck, in 0.5 m quads): a different ramp or bay needs tracks of its own.
- `handprint_rear_window`: The dust film is cut to the saloon's rear glass (3 mm off it): another body needs a film of its own.

## Your game in Godot

Copy `res://cordatix/` into your project, `res://cordatix/shared/` with it (the PSX shaders other Cordatix packs share: the same files).

- **Your project's settings:** the Compatibility renderer, and in Project Settings > Rendering > Limits > OpenGL, Max Renderable Lights 64 and Max Lights Per Object 32 (or more), as this project's `project.godot` sets them. With Godot's defaults (32 and 8) the renderer drops lamps where many are in view, without a word: the arrival goes dark, and which lamps drop changes with where the camera stands, so the clean level does not look the same twice. Set them in a Forward+ or Mobile project too: its web build, and Godot's OpenGL fallback where Vulkan is missing, run on Compatibility. The loop warns as it is ready when the game runs on Compatibility and either is lower.
- **The scene:** `res://cordatix/liminal_psx_parking_anomalies/demo/run.tscn` has `ParkingLevel` (`scenes/parking_level.tscn`, the level, `CordatixParkingLevel`), `Anomalies` (a scene per anomaly, `anomalies/<id>.tscn`), `Player` (the demo's), `Loop` (`CordatixParkingLoop`) and `WorldEnvironment`. Build your level from it, or set the Loop's node paths to your own nodes. The Loop can go anywhere in the tree: one that is ready before the level and the anomalies (above them, or first among its siblings) sets up at the end of that frame, once they are. It does not wait for the player.
- **Before a run:** until a run has begun (`start_run()`, `restart()`, `dress()`, `load_save()` or `start_on_ready`), the loop does nothing and the level shows the start level, clean: a title menu over the scene shows the level the run will start on, and a player walking down a stairwell behind it makes no choice. Your menu's Start is `start_run()`; `restart()` is for after a catch, and sends `run_reset("caught")` first. A player standing on the deck as the scene loads enters the level once the run has begun, after its `floor_started` (a save loaded with `load_save()` sends no `floor_started`; the player enters its level as they stand on the deck).
- **The night:** `scenes/parking_environment.tres` is the level's look: a navy night above and below the city, a fog that leaves that sky alone, the ambient light. Give it to your scene's WorldEnvironment (or your camera): past the parapets a third of the view is its background, so another (Godot's grey, a day sky) shows there on every clean level. Your camera's far plane 90 m or more: the city's far edge is about 85 m from the walk (the demo's camera has 150).
- **The Loop's settings:** `start_floor` (6), `goal_floor` (0), `clean_chance` (0.3), `live_anomalies` (true), `danger_anomalies` (true), `tier_ramp` (true), `draw_seed` (0), `keep_pool` (true), `start_on_ready` (true), `reset_on_catch` (true), `player_feet` (0.0). `draw_seed` 0 draws a new run every time; `keep_pool` carries a new run on through the anomalies the last runs have not shown (a seeded run starts from them all, so it repeats); `start_on_ready` begins a run at the end of the frame the loop is ready in (off, nothing happens until your game begins one); `reset_on_catch` off makes a catch wait for `restart()`, so your game can play its own ending first (the demo does).
- **Signals:** `floor_started(number, anomaly)`, `entered_floor(number, anomaly)`, `chosen(correct, anomaly)`, `run_reset(reason)`, `escaped`, `caught(anomaly)`, `moved(delta)`, `anomaly_event(anomaly, name)` (a level is a floor in the code's names). No audio ships. The seven anomalies that move or change while the player is near send events through `anomaly_event` (`boot_open`, `boot_stop`, `turned` and the rest, listed in `data/anomalies.json`): your sounds and stings go there. The others are set as the level is dressed and send none; the loop's signals mark each level, each choice and a catch for your other sounds. Each stairwell door (`scripts/stair_door.gd`) signals `opening`, `closing` and `latched`. `battens_go_dark` is the danger: the far end of leg B is dark, and the battens go out one by one towards you: walk on into the dark and it catches you; a sound on its events tells a player who looks ahead that it has begun.
- **Your own player:** a `CharacterBody3D` in the group `player` (the stairwell doors open for it) with a `Camera3D` that moves with it rigidly. Its origin at its feet, or set `player_feet` to half its capsule's height. Keep its collision radius 0.4 m or less (the demo's player is 0.3 m): the stairwell doorways are 1 m wide, and an open leaf leaves about 0.9 m of the deck beside it, so Godot's default 0.5 m capsule does not get through (a wider player gets a warning as the level starts). The anomalies see through the viewport's camera; when your game draws its 3D through a SubViewport, set `CordatixParkingSight.default_camera` once. If your camera rig smooths, connect `moved` and jump it too.
- **A scripted start:** `loop.queue(["", "columns_level_above"])` sets the levels to come ("" a clean level) after the run's first; they are used up as they come, a wrong choice or a catch included, and `start_run()` keeps what is left and sends no `run_reset`: a tutorial queues them again on each run's first level (its `entered_floor`, with `start_floor`'s number), as the 1.1 devlog's script does. The draw counts a queued anomaly as shown. `loop.dress(n, id)` dresses a level at once (the showcase uses it, with `start_on_ready` off), and the draw counts its anomaly as shown too: it does not come again before every allowed one has. With no run begun, `dress()` begins one as `start_run()` would (a new draw, the player at the spawn point), on the level it dresses: in your level's `_ready` it takes the place of the start level. After a run has ended (escaped, or a catch waiting for `restart()`), it dresses the level and the loop stays stopped until `start_run()` or `restart()`. An id that is not there gives a clean level and a warning. `queue()` and `dress()` bring the anomaly you name whatever its `from_floor` and `below_start` say and whether `live_anomalies` or `danger_anomalies` is on: a tutorial chooses its own levels, so keep one that reads as a reset (`columns_level_above` showing the start level) off the level right under the start. Until the Loop has set up, `dress()` waits and runs as it does (and returns null), and so do `start_run()`, `restart()` and `load_save()`, while `get_anomaly()` returns null: called from a node above the Loop, whose `_ready` comes before the Loop's, or from your level's own `_ready` when the Loop is above the level or the anomalies (or first among its siblings), whose set-up then waits to the end of the frame.
- **Saves:** `loop.get_save()` and `loop.load_save(data)`: the level, its anomaly and its state, the draw. Loading is quiet (no signals, no events) and leaves the loop unarmed. The player's place is yours to restore: on Continue, put them at the spawn point (`loop.level.spawn_transform()`, `player_feet` higher), where the run scene starts them, or where they stood on the deck. They arm the loop again as they stand on the deck (or look in from its landing), so a save made on the deck makes no choice with the player on the spawn landing, a flight above the deck, nor with a player put back in a stairwell until they have come back to the deck; as they do, they enter its level (`entered_floor`, once). Load in your level's `_ready` (the save takes the place of the run `start_on_ready` would begin at the end of that frame) or from your menu's Continue.
- **StairsOn can move:** `level_longer` makes leg B one column bay longer and moves StairsOn and the far end with it (the level does it: `set_long()`; `level_mirrored` turns leg A's near stretch round: `set_mirrored()`). Read `level.stairs_on` when you need it; never keep its transform from an earlier level.
- **The stairwell doors** open for the player and shut behind them once they are clear of the leaf, by the player's own collision radius (or have walked away); the loop waits for both to be shut before a move. `open_now(degrees)` and `shut_now()` set one at once (a cutscene). The two are hinged on the same side, since the stairwells are built alike for the move.
- **The cars:** a parked car is a `CordatixParkingCar` (`scripts/car.gd`): `door_angle`, `boot_angle`, `headlights`, `tail_lights`, `dome_light`, `boot_lamp`, `hazards`. Its glass is a body of its own in the group `anomaly_see_through`: the player collides with it, an anomaly's sight sees through it. Ours never move a car towards the player or into the walk; keep to that in your own, and move a car while nobody sees it.
- **Your own anomaly:** a scene whose root extends `CordatixParkingAnomaly`, under the `Anomalies` node (the loop finds it). `_apply(on)` makes the change and undoes it exactly. A live one changes in `_live(delta)`, only where a `CordatixParkingSight` says nobody sees (its `seen` and `unseen` signals, `is_seen`) or slowly. Put the sight's points on the thing's surface, or add its own bodies' RIDs to the sight's `exclude` (as `boot_opens.gd` does): a point inside its own collision is never seen, and the thing would change in plain view. Its helpers: `at(path)` (a node of the level), `feet()` (where the player stands), `set_lamp(path, on)`, `set_surface()` and `restore_surface()`, `show_node(node, on)` (a node of yours, with its collision), `in_trigger()` and `event.emit(name)`. Set its `id`, `tier`, `kind`, `family` and `description` on the root, and for the draw `weight` (1; 0 leaves it out of the draw, though `queue()` still brings it), `from_floor` (it comes only on this level and below) and `below_start` (only this many levels under the start: `columns_level_above` waits two, or the level above it shows would read as a reset). The loop calls `_apply(false)` once at setup, before any `_apply(true)`: undo to the level's own state, not to something only an earlier `_apply(true)` kept. A live one keeps its state in saves: override `get_save()` and `load_save()` (the base saves only whether it is on). To leave one of ours out, set its `weight` to 0 or delete its scene from `Anomalies`.
- **The PSX look:** the demo's P key swaps each surface for its PSX copy (`CordatixParkingAnomaly.psx_look()`) and back. Change a material only with `set_surface()` or `set_lamp()`: they put it on in the look the level wears and bring back the level's own material.
- **Decals and shadows:** decals (the bay lines, the arrows, oil, tyre marks, contact shadows, the counter's glyphs) are drawn without the vertex snap and pulled 1.5 % of their distance towards the camera, so the face behind never shows through. The car park's lamps cast no shadows; under a light of yours that does, a decal can fall in its own shadow: turn shadows off for that light, or set the decal material's metadata `psx_depth_bias` to 0.

## Unity and Unreal

The playable game is the Godot project; for Unity and Unreal the pack has the models, the level's layout, the counter's glyphs, what each anomaly changes and the loop above in pseudo-code.

- **Models:** `GLB/`, `FBX/` (with `textures/`) and `OBJ/` (with `.mtl` and `textures/`). Every piece, prop and car in each of its states is its own file: `car_saloon`, `car_saloon__navy`, `car_saloon__silver`. Parts that move (a stair door's leaf, a car's door and boot lid) are objects of their own, their pivots at the hinge.
- **A car's lamps:** each lamp is a part of its own, unlit, named after its car (`car_estate_Head`, `car_estate_Tail`, `car_estate_Ind`, `car_estate_Dome`, `car_estate_BootLamp`); its lit mesh is in `car_estate__lamps_on`, `car_hatchback__lamps_on`, `car_saloon__lamps_on` and `car_van__lamps_on` (`car_estate_HeadOn`, `car_estate_TailOn` ...), each at its place in the car's frame: put it under the car and show a lamp's lit part in place of its unlit one. `Dome` and `DomeOn` also hold the cabin's seats and headliner, unlit and lit, so a lit cabin glows through the glass. The lights themselves (`HeadBeam`, `TailGlow` ... in the table below) are the Godot scenes': the models carry none.
- **The level:** `Layout/parking_level.glb` and `.fbx` are the whole level assembled (the deck and both stairwells, every storey) as the clean level shows it, each node named by its path in the Godot scene with _ for / (`Level_Cars_Car01`; a part that moves adds its own name, `Level_Cars_Car01_DoorFL`; a column's glyphs theirs, `Level_Columns_Column01_GlyphLevelE0`), the counter showing level 6. The GLB keeps the Godot scene's nesting; the FBX is two levels deep, as every piece's own FBX is (`Level`, `StairsBack` and `StairsOn` at the top, every model directly under its own at its place; a moving part keeps its pivot, so it still turns on its hinge), so that every importer places it alike. `Layout/parking_level.csv` gives every piece of it (its node's path, its file, its place in metres, +Y up and -Z north, its turn about +Y, the faces a column numbers); the stairwells' pieces are in their stairwell's frame, which the stairwell's own row places, and rows marked `shown: no` are what the level hides on a clean level: the bay `level_longer` adds, what shows while `level_mirrored` turns leg A, the extra column. `Layout/parking_level_extras.glb` and `.fbx` have those hidden pieces (under `Hidden`) and every anomaly's own models at their places, each anomaly under a node of its name (in the FBX, every model and marker directly under it): the props, a marker where its person stands (put the person's own file there), a marker for each light it brings (its energy, range and colour in its row's note), where a car stands once moved and where each fitting the lowered soffit takes down stands (a marker named by the node that moves, with its whole turn and scale). `Layout/anomaly_props.csv` lists them (the anomaly, its node in the Godot scene, the file, the place and turn, its node in the extras file, a note), with the people's collision.
- **Axes:** every place in `Layout/` is in the files' own frame (metres, +Y up, -Z north, a turn about +Y: Godot's). Import `parking_level_extras` with the same settings as `parking_level`, and your importer turns both into your engine's axes alike (Unity is left-handed, Unreal is Z-up in centimetres), so the anomalies' models line up with the level. A row you place by hand needs the same change of axes: placing from the extras file is the sure way.
- **The counter:** `Counter/glyph_slots.csv` gives every slot a level number's glyph fills (a column's band on the faces its aisle reads, the LEVEL panels, the hanging sign, the WAY OUT sign's arrow) in its piece's frame, the way it faces and its atlas (`sign_park_glyphs` and its two colourways, in `Counter/`), and `Counter/glyph_cells.csv` each character's cell. A quad on each slot, mapped to its character's cell, writes the level.
- **The anomalies:** `Anomalies.csv` gives each one's anchor, what it changes (the node, the change, to what), when a live one acts and how slowly (its trigger: a radius round its anchor or a box the player's feet enter), its events, its draw settings (`weight`, `from_floor`, `below_start`) and its notes (above); `Layout/anomaly_props.csv` and the extras file where its own models stand. `Godot/cordatix/liminal_psx_parking_anomalies/data/anomalies.json` has the same with each one's area (where its change shows). The states it shows are the models' states.
- **The people:** FBX and GLB with their clips (in Unity, import the FBX with a Generic rig; in the FBX each clip's name begins with the person's, `Car Park Attendant|Standing` for the GLB's and `Events/`' `Standing`), OBJ a file per pose, and `Events/`: each person's clip events (`_events.csv`: clip, frame, event) and states (`_states.json`: their clips, transitions and exit times). When and how fast each one acts is its anomaly's, in `Anomalies.csv`; nobody ever comes nearer to the player.
- **Lights** (the level's lamps, the open ramp's and a car's, without shadows; energy as Godot's light energy; the light's place in its piece's own frame, metres from its origin, +Y up, a wall item's front +Z and a car's nose -Z, a spot pointing along -Z; every light an anomaly brings is a row of `Layout/anomaly_props.csv` too, at its place in the level). A light placed by hand needs the Axes item's change: in Unity a Spot Light shines along its own +Z, so a spot of this table turns half round; in Unreal the frame is Z-up and in centimetres.

| Lamp | Piece | Light in the piece | Energy | Range | Colour |
|---|---|---|---|---|---|
| Fluorescent batten (the level) | `batten` | 0, 1.95, 0 | 0.75 | 6.5 m | #dbf2ed |
| Blue batten (batten_blue) | `batten_blue` | 0, 1.95, 0 | 0.75 | 6.5 m | #94b8ff |
| Sodium batten (sodium_light, every batten) | `batten_sodium` | 0, 1.95, 0 | 0.75 | 6.5 m | #ff9938 |
| Ramp lamp (ramp_shutter_up) | `ramp_lamp` | 0, 0, 0.35 | 2.4 | 3.5 m | #e6f5f2 |
| Stairwell bulkhead | `stair_bulkhead` | 0, 0.08, 0.25 | 0.85 | 4.4 m | #e6f5f2 |
| Help point's call lamp (calling; in the level, `help_call_light` lights the help point with a light of its own: its row in `Layout/anomaly_props.csv`) | `help_point__calling` | 0, 0.234, 0.33 | 0.25 | 1.2 m | #ffad4d |
| Pay machine's screen | `pay_machine` | 0, 1.308, 0.53 | 0.2 | 1.4 m | #9ee68c |
| Boot lamp | `car_estate` BootGlow | 0, 1.24, 1.74 | 0.3 | 1 m | #fff0cc |
| Interior light | `car_estate` Cabin | 0, 1.32, -0.1 | 2 | 1.2 m | #fff0cc |
| Hazard lights (each corner) | `car_estate` Hazard* | ±0.8, 0.6, -2.37 and 2.36 | 0.3 | 1.4 m | #ff8f1f |
| Headlights (a spot, its cone) | `car_estate` HeadBeam | 0, 0.57, -2.32 | 1.6 | 10 m, 34 degrees from its axis (a 68-degree cone: Unity's Spot Angle 68, Unreal's Outer Cone Angle 34) | #fff0cc |
| Tail lights | `car_estate` TailGlow | 0, 0.66, 2.46 | 0.35 | 1.6 m | #ff291a |
| Boot lamp | `car_hatchback` BootGlow | 0, 1.18, 1 | 0.3 | 1 m | #fff0cc |
| Interior light | `car_hatchback` Cabin | 0, 1.26, 0.2 | 2 | 1.2 m | #fff0cc |
| Hazard lights (each corner) | `car_hatchback` Hazard* | ±0.74, 0.6, -2.08 and 2.07 | 0.3 | 1.4 m | #ff8f1f |
| Headlights (a spot, its cone) | `car_hatchback` HeadBeam | 0, 0.57, -2.03 | 1.6 | 10 m, 34 degrees from its axis (a 68-degree cone: Unity's Spot Angle 68, Unreal's Outer Cone Angle 34) | #fff0cc |
| Tail lights | `car_hatchback` TailGlow | 0, 0.66, 2.17 | 0.35 | 1.6 m | #ff291a |
| Boot lamp | `car_saloon` BootGlow | 0, 0.76, 1.9 | 0.3 | 1 m | #fff0cc |
| Interior light | `car_saloon` Cabin | 0, 1.28, -0.02 | 2 | 1.2 m | #fff0cc |
| Hazard lights (each corner) | `car_saloon` Hazard* | ±0.8, 0.6, -2.33 and 2.32 | 0.3 | 1.4 m | #ff8f1f |
| Headlights (a spot, its cone) | `car_saloon` HeadBeam | 0, 0.57, -2.28 | 1.6 | 10 m, 34 degrees from its axis (a 68-degree cone: Unity's Spot Angle 68, Unreal's Outer Cone Angle 34) | #fff0cc |
| Tail lights | `car_saloon` TailGlow | 0, 0.66, 2.42 | 0.35 | 1.6 m | #ff291a |
| Boot lamp | `car_van` BootGlow | 0, 1.55, 1.42 | 0.3 | 1 m | #fff0cc |
| Interior light | `car_van` Cabin | 0, 1.5, -0.18 | 2 | 1 m | #fff0cc |
| Hazard lights (each corner) | `car_van` Hazard* | ±0.82, 0.6, -2.27 and 2.27 | 0.3 | 1.4 m | #ff8f1f |
| Headlights (a spot, its cone) | `car_van` HeadBeam | 0, 0.57, -2.22 | 1.6 | 10 m, 34 degrees from its axis (a 68-degree cone: Unity's Spot Angle 68, Unreal's Outer Cone Angle 34) | #fff0cc |
| Tail lights | `car_van` TailGlow | 0, 0.66, 2.37 | 0.35 | 1.6 m | #ff291a |

- **The night** (`scenes/parking_environment.tres`): a colour background, #111322 (the navy above and below the city), fog (#040505, density 0.035) that leaves that sky alone, ambient light #1c2124 at 0.35; a far plane of 90 m or more.
- **The look:** set the textures to point (nearest) filtering, without compression. The PS1 vertex snap and the dither are your engine's shaders.
- **The move:** the pseudo-code's matrix, StairsBack x translate(0, +/-3, 0) x inverse(S), needs the two stairwells built alike and their storeys 3 m apart; the layout gives both stairwells' frames.

## Blender

`Blender/` holds the asset library: every piece, prop and car in each of its states as an asset, in catalogs by group, with previews, and a .blend per person with their clips as actions. An asset is one mesh, each state as it shows; GLB, FBX and OBJ have the moving parts apart.
Add the folder in Preferences > File Paths > Asset Libraries, or open the files.

## Scale, pivots and textures

- Metres, +Y up, a 2 m grid; a storey is 3 m deck to deck, the soffit (the slab's underside) 2.6 m over the deck and the beams' undersides 2.2 m, as a car park's.
- A wall piece stands on the north edge of its 2 m cell (its face 0.8 m from the cell's middle); the deck and the soffit fill their cells; a prop or a car stands on y = 0, centred on its footprint; a wall item's origin is the bottom middle of its back; a ceiling item hangs with its top at the soffit.
- Textures at 64 px/m (the signs' and plates' faces 128 px/m), at most 256 px and 64 colours, nearest filtered. Decals (the bay lines, the arrows, oil stains, tyre marks, contact shadows, the LEVEL panels) are see-through textures on thin faces.
- The deck, the walls and the soffit are mapped to the world (1 m is 64 px), so any 64 px/m texture fits them as it is: Liminal PSX Textures' car park concrete and walls among them.

## More Cordatix packs

- [Liminal PSX Anomalies](https://cordatix.itch.io/liminal-psx-anomalies)
- [Liminal PSX Office Kit](https://cordatix.itch.io/liminal-psx-office-kit)
- [Liminal PSX Office Props](https://cordatix.itch.io/liminal-psx-office-props)
- [Liminal PSX Textures](https://cordatix.itch.io/liminal-psx-textures)
- [Silent Dread](https://cordatix.itch.io/silent-dread)

## License

Use in unlimited personal and commercial projects. Edit freely. Do not resell or redistribute the assets themselves. Credit appreciated but not required. (LICENSE.txt)

## What's new in 1.1

- `load_save()` leaves the loop unarmed: the player arms it again as they stand on the deck, so a save made on the deck and loaded with the player on the spawn landing makes no choice by itself (1.0's made one on the first frame: on a clean level a wrong one, and the run started over).
- The Loop does not wait for the player: in a level ordered the level, the anomalies, the Loop, then the player, it sets up at once, so the level's own `_ready` finds the anomalies and `dress()` works there (1.0's waited for the player, and gave null).
- A level shown with `dress()` counts in the draw as a drawn one does: its anomaly does not come again before every allowed one has (1.0's could come straight back). With no run begun, `dress()` begins a whole run, as `start_run()` does: a new draw, the player at the spawn point (1.0 left them where they stood, and the next level clean).
- The showcase lists the anomalies of your own families after the six, each family together under its own name (1.0 put "Your own" over every change of family).
- For Unity and Unreal: the README's lamp table gives where each lamp's light stands in its piece; `Layout/anomaly_props.csv` and the extras file hold every light an anomaly brings (1.0's lacked five: the open ramp's lamp, a moved car's stop lamp and three the anomalies' scripts make) and, for the lowered soffit, how high its model stands and where each fitting it lowers goes; the README names the people's clips and the cars' parts as the files have them.
- The README says what to do before a run (your menu's Start), on Continue (where to put the player) and in a scripted start, and its last line links to the page's rating form.

## Updates

Updates are free: download the new zips from the store page and copy them over the old files. Every Godot resource keeps its path and UID across versions, so your scenes stay connected. Copying replaces the shipped files: keep your own edits to the pack's scripts, scenes or materials in copies. From 1.0: `dress()` with no run begun now begins a whole run, as `start_run()` does, and puts the player at the spawn point, so place yours after it; on Continue, put the player at the spawn point or where they stood on the deck, as the loop arms again once they stand on it, and a save made on the deck sends `entered_floor` once as they do (1.0's armed at once and sent none); a save 1.0 wrote loads as it is.

Used this pack in your game? A rating on its itch.io page helps other developers find it: https://cordatix.itch.io/liminal-psx-parking-anomalies/rate
