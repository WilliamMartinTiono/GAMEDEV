# Performance and profiling notes

How to check that Lexoria runs smoothly, and what to look at first.

## Running the Profiler

1. Open the Loading scene and press Play (Play always starts from Loading).
2. Open **Window > Analysis > Profiler**, keep **CPU Usage**, **Rendering**, **Memory** and **Audio** on.
3. Play one normal battle and one boss battle (Chapter 5 has the heaviest board: 5x5 with locks and Darkness).
4. For a real measurement, make a Development Build with **Autoconnect Profiler** and profile the player, not the editor.

Targets on a mid-range laptop: 60 fps (16.6 ms per frame), no GC spikes above 1 ms during the player turn.

## What to watch

| Area | Where | Expected |
|---|---|---|
| UI rebuilds | `Canvas.BuildBatch`, `Canvas.SendWillRenderCanvases` | Spikes only when tiles fall or the word changes. The turn timer updates its text only when the shown second changes. |
| Sprite animation | `Animator.Update` | One Animator per visible character (hero, Guardian, enemy). An Animator is enabled only when the character has an animation controller. |
| Effects | `EffectManager` sparks, bursts, damage text | Spark particles come from a pool of 96 images; a long word spawns at most about 30 sparks. |
| Audio | Audio panel | Music and ambience stream from disk (Streaming load type); SFX are decompressed on load. At most 2 music voices during a crossfade plus 1 ambience. |
| GC Alloc | CPU Usage, GC Alloc column | Near 0 B per frame while idle. Allocations are expected when a word is resolved, and when the hint searches about 1,000 words (once per press). |
| Memory | Memory panel, Textures | Letter sheets are 2048x2048 (compressed). Animation sheets are uncompressed pixel art; keep new sheets at 128 px frames (160 px for bosses). |

## Local play log

Every finished battle appends one JSON line to `analytics.jsonl` in `Application.persistentDataPath` (menu **Lexoria > Show Analytics Log**). Use it with the Profiler to compare turns, damage and HP per battle when balancing. Nothing is sent over the network.
