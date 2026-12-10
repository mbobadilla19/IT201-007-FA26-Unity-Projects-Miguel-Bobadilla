# Silent Dread

Twelve animated PS1-style horror set pieces for Godot 4, Unity, Unreal and Blender: moments when someone is in the room who should not be. Each piece has its states, the slow changes that play while the player watches, and the changes that happen only while the player looks away. Nothing attacks. In Godot they run themselves; in every engine the models, the clips and a sheet of each piece's states and events are there to build them. By Cordatix.

- **12 set pieces, 53 states**, 1,170-6,700 triangles each; 256 x 256 textures (at most 64 colours, light and shade baked in, nearest filtering)
- **77 clips at 30 fps:** each state's loop and each transition between states, made to join without a jump
- **Godot 4.3+:** drop a piece in a room and it plays itself: it watches with its own sight (rays to the camera, not just the screen), changes only while nobody sees it, and a person in it turns slowly to the player. Each piece comes with its triggers set; yours can replace them. Signals, events, saves and `armed` for your story. A demo house with every piece in it, and a showcase
- Formats: GLB and FBX (Unity, Unreal) with every clip, OBJ + MTL (a file per pose), Events (each piece's states, transitions, exit times and events as JSON and CSV) and a Blender asset library
- Metres, +Y up, the origin on the floor; every piece faces +Z in GLB, FBX and OBJ (in Godot, -Z: its scene turns it)

## The set pieces

| Set piece | States | Triangles | Size w x d x h (m) | What happens |
|---|---|---|---|---|
| Rocking Grandmother | `rocking`, `still`, `listening`, `watching`, `empty`, `empty_bare` | 3,898 | 0.60 x 1.15 x 1.09 | An old woman knitting in her rocking chair. She stops; her bowed head turns slowly to you; look away and the chair is empty, her knitting left on the seat. |
| Family Dinner | `eating`, `still`, `turned`, `gone` | 6,700 | 2.61 x 2.35 x 1.29 | Three adults at a laid table, heads bowed over their plates, and a fourth chair pulled out for you. They stop eating; look away and all three have turned to the empty chair; look away again and they have gone, their plates half eaten. |
| Prayer Corner | `praying`, `still`, `glance`, `turned`, `gone` | 1,944 | 0.78 x 1.38 x 1.24 | A nun kneeling at a plain prie-dieu, her back to the room, swaying as she prays. She stops when you come in; look away and her head has turned a few degrees; look away again and she is looking at you over her shoulder; look away once more and only her folded veil is left. |
| Curtain Figure | `standing`, `closer`, `gone`, `open` | 1,170 | 1.58 x 0.30 x 2.43 | Someone stands behind the closed curtains of a lit window at night. Look away and they are closer, a hand pressed into the cloth; come near and they are gone. |
| Bed Lump | `breathing`, `still`, `empty`, `hand` | 3,709 | 2.05 x 1.13 x 1.26 | Someone lies curled up under the covers of an old iron bed, breathing. Walk in and the breathing stops; look away and the bed is empty; look away again and a hand reaches out from under it. |
| Hanging Coat Illusion | `hanging`, `leaning`, `closer`, `gone` | 1,367 | 0.63 x 0.83 x 1.79 | A long coat on a coat stand that, for a moment, is someone standing. Look away and back: the coat is filled, the hat has come down onto the collar; again: a step nearer; again: gone, the hat on the floor. |
| TV Face | `off`, `static`, `face`, `close`, `off_print` | 1,760 | 1.00 x 0.77 x 0.85 | A wooden console TV whose screen shows a pale face that keeps looking at you. It switches on, the face rises through the snow; look away and it is pressed to the glass; come close and the screen dies, leaving a print on the glass. |
| Nursery Mobile Shadow | `turning`, `reaching`, `leaning`, `still`, `tucked` | 1,696 | 2.50 x 1.52 x 1.87 | An empty crib with a mobile turning over it and a night lamp at its foot. The toys' shadows turn on the wall behind; look away and two hands rise in them, then a figure bends over the crib. Come close and they sink away, the mobile slows to rest. |
| Doorway Peeker | `closed`, `ajar`, `peeking` | 1,920 | 1.24 x 1.39 x 2.20 | A painted door in its frame opens a hand's width by itself; look away again and a man leans out from behind its edge, half a face, a shoulder, four pale fingers on the wood. Come closer and he draws back, slowly, and the door shuts. |
| Whisper Cabinet | `ajar`, `fingers`, `closed`, `open` | 1,962 | 1.08 x 0.92 x 2.00 | A tall dark wardrobe stands with one door ajar and a dress's pale lace cuffs in the gap. Look away and a hand with four pale fingers is hooked round the door's edge from inside; look away again and the door is shut, a piece of her skirt caught in it, its lace hem hanging. |
| Hallway Wheelchair | `still`, `turned`, `closer`, `rolling` | 1,286 | 0.65 x 1.01 x 0.94 | An empty old hospital wheelchair at the end of a corridor, its back to you. Look away and back: it faces you; again: it is nearer; again: it is already rolling slowly towards you. Nobody is in it. |
| Under the Tablecloth | `shifting`, `feet`, `turned`, `breathing`, `gone` | 1,996 | 1.04 x 1.05 x 0.76 | A small table with a heavy cloth to the floor, and two bare feet under its hem. A foot taps; walk in and it stops. Look away and the feet have turned to you; look away again and someone is breathing under the cloth; come close and it hangs empty. |

### Rocking Grandmother

- `rocking`: she rocks and knits, her head bowed
- `still`: the chair has stopped; her needles are still
- `listening`: her knitting laid down, she holds her breath; her bowed head turns to you, her face hidden
- `watching`: optional: her head comes up out of her hunch; she looks at you
- `empty`: her chair; her knitting on the seat, the wool on the floor
- `empty_bare`: the chair alone, a plain prop
- In view: `StopRocking` (rocking to still, 2.4 s); `StopRockingHalf` (rocking to still, 2.4 s); `Listen` (still to listening, 4.0 s); `RaiseHead` (listening to watching, 6.2 s)
- Its triggers (from `rocking`): the player walks into its room (in `rocking`): `still`; after 1 ± 0.5 s (in `still`): `listening`; the player looks away for 0.75 s (in `listening` or `watching`): `empty`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Family Dinner

- `eating`: heads bowed over their plates; knife and fork, a bite, a slow chew, each on their own rhythm
- `still`: they have stopped, cutlery in hand, heads still bowed
- `turned`: all three have turned to look at the empty chair: faces pale, ordinary, fixed
- `gone`: the table as they left it: half-eaten plates, their chairs pushed back, a glass tipped over
- In view: `StopEating` (eating to still, 3.4 s); `StopEatingHalf` (eating to still, 3.4 s)
- Its triggers (from `eating`): the player walks into its room (in `eating`): `still`; the player looks away for 0.75 s (in `still` or `turned`): `turned, then gone`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Prayer Corner

- `praying`: she sways slowly as she prays, her head bowed, her back to the room
- `still`: she has stopped: her head up out of the bow, quite still, her back to you
- `glance`: found with her head turned a few degrees towards the room
- `turned`: found looking at you over her shoulder
- `gone`: the kneeler; her folded veil on its ledge, one end hanging
- In view: `StopPraying` (praying to still, 2.6 s); `StopPrayingHalf` (praying to still, 2.6 s)
- Its triggers (from `praying`): the player walks into its room (in `praying`): `still`; the player looks away for 0.75 s (in `turned`): `gone`; the player looks away for 0.75 s (in `still` or `glance`): `glance, then turned`; the player comes near (within 1.4 m) (in `still` or `glance`): `turned`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Curtain Figure

- `standing`: a person's shadow stands behind the closed curtains, swaying a little
- `closer`: the shadow is larger and sharper, a hand pressed into the cloth
- `gone`: the lit curtains and nobody; the cloth still holds the hand's shape
- `open`: the curtains drawn apart: an empty lit window
- In view: `OpenCurtains` (gone to open, 2.0 s)
- Its triggers (from `standing`): the player looks away for 0.75 s (in `standing`): `closer`; the player comes near (within 1.5 m) (in `standing` or `closer`): `gone`; your code calls interact(): `open`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Bed Lump

- `breathing`: someone lies curled under the covers, asleep: their side rises and falls
- `still`: the breathing has stopped; the chest is held high
- `empty`: nobody under the covers: they lie thrown back and rumpled, the pillow dented
- `hand`: the bed is empty; a hand reaches out from under it onto the floor
- In view: `HoldBreath` (breathing to still, 2.0 s); `HoldBreathHalf` (breathing to still, 2.0 s)
- Its triggers (from `breathing`): the player walks into its room (in `breathing`): `still`; the player looks away for 0.75 s (in `still` or `empty`): `empty, then hand`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Hanging Coat Illusion

- `hanging`: the coat limp on its hook, thin, its shoulders pulled up to a peak, the sleeves flat in front, the hat on the pole's top; a sway of half a degree
- `leaning`: the coat stands as if worn: filled out, one sleeve bent with the forearm forward and down, the hat down on the collar, tilted; a slow breath
- `closer`: the same posture, the stand and the coat 0.6 m nearer, turned to face you
- `gone`: the stand bare where it stood; the hat on the floor in front of its foot
- Its triggers (from `hanging`): 3 s after the player walks into its room (in `hanging`): `leaning`; the player looks away for 0.75 s (in `leaning` or `closer`): `closer, then gone`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### TV Face

- `off`: the screen dark: glass with a faint reflection; silent
- `static`: the screen on: snow behind a thin veil of snow, a steady cool glow
- `face`: a man's face behind the veil, turning to look at you wherever you stand; a very slow breath
- `close`: his face pressed to the glass, nose and cheeks flattened, found turned towards you
- `off_print`: the screen dark again; on the inside of the glass, the greasy print of his face: brow, nose, cheeks and lips
- In view: `TurnOn` (off to static, 1.2 s); `FaceIn` (static to face, 2.4 s); `TurnOff` (face to off, 1.2 s); `TurnOffHalf` (face to off, 1.2 s); `TurnOffPrint` (close to off_print, 1.2 s)
- Its triggers (from `off`): the player walks into its room (in `off`): `static`; after 1.5 ± 0.5 s (in `static`): `face`; the player looks away for 0.75 s (in `face`): `close`; the player comes near (within 1.2 m) (in `face`): `off`; the player comes near (within 1.2 m) (in `close`): `off_print`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Nursery Mobile Shadow

- `turning`: the mobile twisting to and fro, its five shadows turning on the wall
- `reaching`: the same, and two hands rise out of the crib's shadow, reaching for the toys
- `leaning`: the same, and the shadow of a person bent over the crib, an arm reaching down into it
- `still`: the mobile at rest, every toy facing the room, the toys' shadows true; nobody
- `tucked`: the same, the blanket drawn over the mattress and tucked in at the sides
- In view: `StopReach` (reaching to still, 3.0 s); `StopReachB` (reaching to still, 3.0 s); `StopLean` (leaning to still, 3.0 s); `StopLeanB` (leaning to still, 3.0 s)
- Its triggers (from `turning`): at the start: `turning`; the player looks away for 0.75 s (in `turning` or `reaching`): `reaching, then leaning`; the player comes near (within 1.5 m) (in `reaching` or `leaning`): `still`; the player looks away for 0.75 s (in `still`): `tucked`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Doorway Peeker

- `closed`: the door shut
- `ajar`: the door open a hand's width, darkness behind it
- `peeking`: the door open 28 cm; half a face, a shoulder and four fingers on the edge lean out of the dark; a very slow breath
- In view: `Withdraw` (peeking to closed, 3.0 s)
- Its triggers (from `closed`): 3 s after the player walks into its room (in `closed`), once: `ajar`; the player looks away for 0.75 s (in `ajar`): `peeking`; the player comes near (within 2 m) (in `peeking`): `closed`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Whisper Cabinet

- `ajar`: the right-hand door open a hand's width and more, a dress's pale lace cuffs in the dark gap
- `fingers`: the door a little wider; a hand hooked round its edge from inside, four pale fingers on the door's front, a cuffed sleeve going back into the dark; a whisper now and then
- `closed`: both doors shut; a piece of her skirt caught in the seam, bulging out of it, its cream lace hem hanging below
- `open`: optional: both doors open on the hanging clothes; nobody there
- In view: `OpenDoors` (closed to open, 3.0 s)
- Its triggers (from `ajar`): 3 s after the player walks into its room (in `ajar`), once: `fingers`; the player looks away for 0.75 s (in `fingers`): `closed`; your code calls interact() (in `closed`): `open`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Hallway Wheelchair

- `still`: facing the dead end of the corridor, its back to you, the blanket folded on the seat
- `turned`: found turned to face you; it never turns in view
- `closer`: 1.2 m nearer along its facing
- `rolling`: already rolling slowly towards you when you look back; it stops 0.8 m on, the blanket slid half off the seat
- Its triggers (from `still`): 3 s after the player walks into its room (in `still`): `turned`; the player looks away for 0.75 s (in `turned` or `closer`): `closer, then rolling`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

### Under the Tablecloth

- `shifting`: the front hem lifted over two bare feet that are not at ease: one taps its toes, then the other
- `feet`: the same feet, still, side by side, toes out to the room
- `turned`: the same feet, a step nearer, turned to point at you
- `breathing`: the hem down; someone is crouched under the table, the cloth bulged out by a knee and a shoulder and rising and falling with their breath
- `gone`: nobody: the cloth hangs flat, the front hem caught up on one side, its edge turned back
- In view: `Settle` (shifting to feet, 2.0 s); `SettleRight` (shifting to feet, 2.0 s)
- Its triggers (from `shifting`): the player walks into its room (in `shifting`): `feet`; the player looks away for 0.75 s (in `feet` or `turned`): `turned, then breathing`; the player comes near (within 1.3 m) (in `turned` or `breathing`): `gone`. A move with a transition plays it in view; any other is made the first moment nobody sees the piece.

## How a set piece works

- **States** are what the player finds: a loop each (a breath, a sway, nothing at all), or a move that plays once and stays at its end (the wheelchair's `rolling`). A state can hide some of the piece's meshes (the grandmother's `empty` hides her; her knitting stays).
- **Transitions** are the slow changes that play while the player watches, from one state to the next. Out of a moving loop they start at an exit point, so nothing jumps.
- **Every other change happens only while nobody sees the piece:** looked away from, behind a wall, or out of the room. The player turns back and it is different, and nothing moved while they looked.
- **Triggers** say when it changes: when the player walks in, comes near, looks away, after a time in a state, or when your code says. Each piece's are listed above and in the Catalog.

## Downloads and folders

The pack comes as 3 downloads that unzip into the same folder, `Cordatix_SilentDread_v1.0/`; each has this README, the LICENSE and the Catalog:

- `Cordatix_SilentDread_v1.0.zip`: start here: the Godot project (every set piece, the demo house, the showcase)
- `Cordatix_SilentDread_v1.0_Models.zip`: GLB and FBX (every clip), OBJ (a file per pose) and the Events sheets
- `Cordatix_SilentDread_v1.0_Blender.zip`: the Blender asset library: a .blend per set piece, every clip as an action

| Folder | What it is |
|---|---|
| `Godot/` | Godot 4.3+ project: open `project.godot` and press Play for the showcase; F1 there opens the demo house, and F1 in the house comes back. Or copy the `cordatix` folder into your project |
| `GLB/` | `<piece>.glb`: the piece with every clip, the textures embedded |
| `FBX/` | `<piece>.fbx`: meshes, skeleton and every clip as a take (`<Piece>\|<Clip>`), with `textures/` |
| `OBJ/` | `<piece>__<pose>.obj`: each pose without a skeleton (states that look the same share one), with `textures/` |
| `Events/` | `<piece>_states.json` (states, their clips and hidden meshes, transitions and their exit times, the look) and `<piece>_events.csv` (every event: clip, frame, seconds, normalized time) |
| `Blender/` | a .blend per piece: the piece as a collection asset with a preview, every clip as an action, the textures packed inside (Blender 5.2) |
| `Catalog.csv` | every piece: states, poses, transitions, clips, events, triangles, size, textures, triggers |

## Godot 4

1. Copy `Godot/cordatix/` into your project (keep the folder name): the set pieces are in `cordatix/silent_dread/`, the shared PSX shaders in `cordatix/shared/`, and the free room pieces the demo house is built from in `cordatix/haunted_psx_spaces/` (the same files as in every Haunted PSX pack).
2. Drop `pieces/<piece>.tscn` into a room, its front (-Z) towards where the player comes in. Its `Room` child is a box in front of it (the Catalog's `room_m`: width, metres in front, metres behind) that counts the player in once nothing solid stands between them and the piece: resize its shape to your room (each instance's box is its own: Editable Children, then the `Room/Shape` handles), and keep it from reaching far through walls. The player is a physics body in the group `player`, on a layer the Room's mask has (layer 1). Only a player in the room counts as having seen the piece for a move made when they look away: a glimpse through the doorway changes nothing.
3. The eyes: the current camera sees for every piece. Drawing the 3D through a SubViewport? Set `CordatixDreadSight.default_camera` to its camera, once, in your player script; with no camera at all the pieces count as seen and never change. A person turns to the camera (first person), or to `look_target` (a piece's own) or `CordatixDreadLook.default_target` (every piece's), the player's head, in third person or with fixed cameras. Walls block the sight on layer 1 (`blocking_mask`); glass, grates and fences the player sees through go on another layer or in the group `dread_see_through`. A piece's own body never hides another piece, except the pieces that hide what is behind them (the Catalog's `opaque`: Doorway Peeker, Whisper Cabinet, Under the Tablecloth).
4. In the inspector: `armed` (off: it waits, its clips play, nothing moves it until your story arms it; armed with the player already in its room, it counts as walking in, unless `enter_on_arm` is off), `triggers` (empty: the piece's own, unless `use_default_triggers` is off), `calls` (a method on another node when a state is reached: a door of your level that opens by itself), `enter_area`, `approach_distance`, `unseen_delay`, `reset_after`, `reset_on_exit` and `reset_delay` (start over once the player has left and nobody has seen it for that long; the demo house uses it), `look_at_player`, `look_target`, `body_blocks_sight`, `keep_way` (a piece that steps or turns never closes the way, nor stands in a wall), `psx` (vertex snapping and affine textures), `stepped_fps` (12 or 15: stepped PS1-style animation, the look-at stepping with it; it may change while the piece runs) and `start_state`. A player already in its room when the scene starts (a level start, a checkpoint) sees it play as a player who walks in does.
5. Signals: `state_changed(from, to)`, `transition_started(from, to, clip)`, `revealed(state)` (the first time the player sees a state it reached unseen: your sting), `seen`, `unseen`, `dread_event(event_name, data)`, `loaded(state)`. Methods: `set_state(name, instant)`, `go_to(name)` (by its transitions when seen, at once when not), `play_transition(clip)`, `interact()`, `reset()`, `get_save()` and `load_save(data)` (silent: no calls, no `state_changed`; your save restores what the calls did. It keeps how far a piece stepped toward the player and where it faces, so it loads where it stood whether your game puts the player back before or after; a state whose clip plays once loads at its end). A `sting` event that follows a turn waits for the turn to arrive and carries the degrees the player saw in `data.turn`.
6. No reset by default: a piece that starts over in front of the player is dead. `reset_on_exit` starts it over once the player has left its room and nobody has seen it for `reset_delay` seconds.

Lights: Curtain Figure carries a light (lamp); TV Face carries a light (Screen); Nursery Mobile Shadow carries a light (Night). Each state sets its energy; it never casts shadows (the pieces' shadows are part of their models).
Shadow cards: Nursery Mobile Shadow's shadows on the wall are cut-out cards painted as a pale wall in shade (the demo nursery's paper). On a wall of another colour, tint them with the material's Albedo Color (`materials/nursery_mobile_cut_default.tres`, multiplied into the texture), or repaint the few dark tones of `textures/nursery_mobile_cut_default.png` as your wall in shade.
Bone names: Godot's importer renames a bone that shares its name with one of the piece's meshes, so `Blanket`, `Chair`, `Coat`, `Door`, `Face`, `Feet`, `Fingers`, `Hand`, `Screen`, `Sheet`, `Trace` are `Blanket_2`, `Chair_2`, `Coat_2`, `Door_2`, `Face_2`, `Feet_2`, `Fingers_2`, `Hand_2`, `Screen_2`, `Sheet_2`, `Trace_2` in the imported skeleton (the clips follow; the GLB, FBX and .blend keep the plain names).
Steps: Hanging Coat Illusion and Hallway Wheelchair step toward the player. Standing nearer than a step and its gap, they step only as far as leaves the gap (`Events/<piece>_states.json`: `clamp`), never into the player and never back; the collision body goes along (`CordatixDreadClamp`). Turned to the player, they move along their facing, Hanging Coat Illusion up to 0.6 m and Hallway Wheelchair up to 2.0 m, and never close the way: a step stops short where the player could no longer pass on one side (their own collision shape's width) or where it would stand in a wall (`keep_way`). They turn to the player only as a state begins, so a step never swings round, and only as far as keeps them out of the walls and the way open. In a narrow corridor they step less; they read best with room, in a room or at a dead end (the demo house puts the wheelchair at the end of a passage).
Godot 4.3 run headless (a dedicated server, a CI job) prints one engine line, `Parameter "m" is null` (mesh_get_surface_count), when a skinned model is freed: any skinned GLB does it, with or without these scripts. It is harmless; Godot 4.7.2, and 4.3 drawing on screen, do not print it.
Godot 4.3 saving a level from your game's code (`PackedScene.pack`) writes a piece's empty `triggers` or `calls` list with the wrong element type, and loading that level prints `Cannot assign contents of "Array[Object]"`. Nothing is lost (the lists load as saved); Godot 4.7.2 writes them right.
The demos: `demo/showcase.tscn` shows every piece, state and transition under a few lights (keys on screen). `demo/house.tscn` is a dark house of the free room pieces with every set piece in a room: WASD move, mouse look, Shift run, F flashlight, P PSX look, O stepped animation, F1 the showcase. Its rooms wear finishes of their own: nine seamless textures at 64 px per metre (`floor_boards_worn`, `floor_lino_passage`, `wall_limewash_chapel`, `wall_paint_passage`, `wall_panel_teak`, `wallpaper_bedroom_sprig`, `wallpaper_hall_anaglypta`, `wallpaper_nursery_stripe`, `wallpaper_parlour_damask`) in `cordatix/silent_dread/finishes/` with their materials. `demo/house.gd` lays a room's wall material over the free pieces' rose wallpaper and its floor over their carpet (the room's `finishes` entry); use them in your own rooms as you like.

## Unity and Unreal

- FBX: Unity Scale Factor 1 with Convert Units on, Animation Type Generic; Unreal Import Uniform Scale 1 with Convert Scene Unit on, as a Skeletal Mesh with its animations. The clips are 30 fps takes named `<Piece>|<Clip>`; turn on looping for the clips the states sheet marks `loop`. The bind pose (no clip playing) shows every state's meshes at once: play the start state's clip (the sheet's `start`), which folds away what that state hides.
- A state is its loop clip plus the meshes it hides (`Events/<piece>_states.json`: `clip`, `hides_meshes`). Hide those mesh objects; the clips also scale their bones to nothing, so a clip alone shows its state too.
- A transition is its clip, then the next state's loop. Out of a moving loop, start it at its exit time (the sheet's `exit_time`, normalized in the start loop; Unity: Has Exit Time; Unreal: a transition rule on the loop's time) so nothing jumps; a piece with two transitions out of one loop (the grandmother's StopRocking and StopRockingHalf) takes whichever exit comes first. Out of a breathing loop, the sheet's `may_start_anywhere_with_blend_seconds` gives the blend.
- Changes made while nobody sees the piece are swaps: switch to the next state's loop at once, in a frame when the camera cannot see the piece (off screen, or a raycast from the camera to a few points on it hits a wall first). Check again in the frame you swap.
- Events: `Events/<piece>_events.csv` has every event (clip, frame, seconds, normalized time): add them as Animation Events (Unity) or Notifies (Unreal) for your sounds. No sounds are included.
- Textures: point (nearest) filtering, no compression. Thin parts seen from both sides are modelled with both faces, so back-face culling stays on. Cut-out parts (Rocking Grandmother, Curtain Figure, TV Face, Nursery Mobile Shadow, Whisper Cabinet, Hallway Wheelchair, Under the Tablecloth: the Catalog's `cut_out`) need alpha clipping at 0.5 (Unity: Alpha Clipping 0.5; Unreal: Blend Mode Masked).
- Glow: Curtain Figure, TV Face, Nursery Mobile Shadow shine through an emission map beside the texture, `<texture>_emit.png`. Unity: Emission on, Emission Map = the `_emit.png`, colour white. Unreal: the `_emit` texture into Emissive Color. GLB and .blend carry it.
- A piece that steps toward the player (Hanging Coat Illusion, Hallway Wheelchair) is carried there by the bones the states sheet names (`clamp`: `bones`, and each state's moves in metres, `moves_m_by_state`). So that it never steps into the player, scale each bone's move (its position from rest) as a state is entered: by (the player's distance across the floor from the piece's origin - `front_m` - `gap_m` - the moves already kept) / its move, between 0 and 1, bone by bone in order; a bone whose move is the same as in the last state keeps its scale, so the piece never steps back. Turn the `spin_bones` (wheels) from rest by the last bone's scale, and move the collider with the last bone.
- A piece that turns to the player (Rocking Grandmother, Prayer Corner, Hanging Coat Illusion, TV Face, Hallway Wheelchair, Under the Tablecloth) does it with a look-at, not a clip: turn the bones about the world's vertical by their share of the angle to the player's head, within the limits, at most 30° a second, eased (Unity: Animation Rigging's Multi-Aim Constraint on each bone, weighted by its share; Unreal: a Look At node per bone in the Animation Blueprint). The sheet gives each state that looks its own limits (the grandmother's `listening`: 55° to each side, and the face never lifts). Only the states the sheet marks `looks_at_player` turn. These turn only while nobody sees them (the sheet's `turns_only_unseen`): Prayer Corner's `glance`, `turned`; Hanging Coat Illusion's `closer`, `gone`; TV Face's `close`; Hallway Wheelchair's `turned`, `closer`, `rolling`; Under the Tablecloth's `turned`. Aim them at once, in a frame the camera cannot see the piece, as a swap; every other state that looks turns in view.

| Set piece | Bones and shares | Yaw (°) | Down (°) | Up (°) |
|---|---|---|---|---|
| Rocking Grandmother | Neck 0.4, Head 0.6 | 60 | 15 | 25 |
| Prayer Corner | Neck 0.5, Head 0.5 | 95 | 5 | 12 |
| Hanging Coat Illusion | Turn 1 | 180 | 0 | 0 |
| TV Face | UpperChest 0.15, Neck 0.35, Head 0.5 | 40 | 6 | 8 |
| Hallway Wheelchair | Turn 1 | 180 | 0 | 0 |
| Under the Tablecloth | Feet 1 | 120 | 0 | 0 |

- Lights: put a point light where the table says (metres, +Y up, +Z the piece's front), no shadows; each state's energy is in the states sheet.

| Set piece | Light | Position x, y, z (m) | Colour | Range (m) |
|---|---|---|---|---|
| Curtain Figure | lamp | 0, 1.5, 0.45 | #DBA359 | 3.5 |
| TV Face | Screen | 0, 0.61, 0.46 | #9CC4E8 | 3.6 |
| Nursery Mobile Shadow | Night | 0.8, 0.46, 1 | #FFB36B | 4.6 |

## Blender

Add the `Blender/` folder as an asset library (Preferences > File Paths > Asset Libraries) and drag a piece in from the Asset Browser, or open its .blend. Its clips are actions: pick one in the Action Editor (Dope Sheet > Action). Each state is also a pose asset in the same catalog ("<Piece>: <state>"): apply it in pose mode to put the piece in that state. A state that hides a mesh scales its bone to nothing.

## Content note

Quiet horror: people in rooms where they should not be, ordinary and still, and the traces they leave. No attack, no blood, no gore, and no children.

## License

Use in unlimited personal and commercial projects. Edit freely. Do not resell or redistribute the assets themselves. Credit appreciated but not required. See LICENSE.txt.

## More Cordatix packs

- Haunted PSX Spaces: https://cordatix.itch.io/haunted-psx-spaces
- Haunted PSX Monsters: https://cordatix.itch.io/haunted-psx-monsters
- Haunted PSX Props: https://cordatix.itch.io/haunted-psx-props
- Haunted PSX Interior Textures: https://cordatix.itch.io/haunted-psx-interior-textures
- Liminal PSX Office Kit: https://cordatix.itch.io/liminal-psx-office-kit

Free sampler (Hanging Coat Illusion, every state and clip): https://cordatix.itch.io/silent-dread-free

Made with procedural code and AI assistance, checked with automated tests and in-engine renders.
