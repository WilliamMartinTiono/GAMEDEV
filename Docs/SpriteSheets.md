# Lexoria: sprite sheet specification and AI image prompts

This file describes every animated sprite sheet the game can use, and gives prompts ready to paste into an image generator.
Once the sheets exist, Unity turns them into Animation Clips and Animator Controllers automatically. Until then, the game keeps using the procedural motion.

## 1. How Unity picks the sheets up

1. Save each animation as **one PNG per state**: `Assets/Art/Animations/<art name>/<State>.png`.
   - `<art name>` is the file name of the current static art, without `.png`. Examples: `Karakter Utama`, `Fang`, `Corrupted Wolf`, `LORD OBLIVION`.
2. Each PNG is a **single horizontal strip of square frames**:
   - Frame size = strip height. For example, 8 frames at 256 px make a 2048 x 256 PNG.
   - Transparent background.
   - No gaps or padding between frames.
3. In Unity, run **Lexoria > Build Animations**, or **Lexoria > Build Project**. The builder then:
   - slices the strips;
   - creates `Assets/Animations/<art name>/<State>.anim` and `<art name>.controller`;
   - assigns the controller to the character or enemy data.

   The prefabs already have an Animator. The battle code fires the Attack, Hit, Skill, Death, Victory, Charge, Special and Phase triggers, plus the Moving bool.
4. **Idle is required.** Any state that is missing falls back to the procedural animation.

| State file | Used for | Frames | Plays at | Loops |
|---|---|---|---|---|
| `Idle.png` | standing in battle | 6-8 (generated sheets use 8) | 8 fps | yes |
| `Walk.png` (monsters may use `Move.png`) | entering the battle | 8 | 12 fps | yes |
| `Attack.png` | word attack / enemy attack | 8 | 14 fps | no |
| `Skill.png` | companion skill / buff | 8 | 12 fps | no |
| `Hit.png` (or `Hurt.png`) | taking damage | 4 | 12 fps | no |
| `Death.png` | defeat (holds the last frame) | 8 | 10 fps | no |
| `Victory.png` | after winning | 6 | 10 fps | yes |
| `Charge.png` (bosses) | wind-up before a heavy attack | 6 | 10 fps | no |
| `Special.png` (bosses) | heavy / special attack | 8 | 14 fps | no |
| `PhaseTransition.png` (bosses) | at half HP | 8 | 10 fps | no |

**Monsters** need Idle, Move, Attack, Hit and Death. **Bosses** add Charge, Special and PhaseTransition.

## 2. Shared art direction (put this at the start of every prompt)

```
Modern high-quality pixel art sprite sheet for a premium indie fantasy RPG, chibi proportions
(head about 1/3 of body height), clean 1-pixel dark outlines, soft cel shading with 3-4 tones per
color, subtle rim light, limited cohesive palette, no anti-aliasing blur, no text, no watermark,
transparent background. One single horizontal row of N square frames of equal size (256x256 each),
character centered in every frame, feet on the same baseline 16 px above the bottom edge, same scale
and same camera in every frame, side three-quarter view.
```

- Heroes and companions **face right**. Monsters and bosses **face left**.
- Keep each character's current colors, outfit and props exactly. The static art in `Assets/Art/Characters/Aset Utama` and `Assets/Art/Enemies` is the reference. Attach it to the generator as an image reference if it supports that.

## 3. Playable characters (face right)

| Art name | Identity to keep |
|---|---|
| `Karakter Utama` (Lexi, the hero) | Young scholar boy, messy brown hair, brass goggles on his head, yellow scarf, teal-blue coat over a cream shirt, brown belt with pouches, dark trousers, brown boots. Carries an open brown spellbook and a quill. Floating golden letters (A, B, C, W, K) appear when he casts. |
| `Fang` | Grey and white wolf pup, big amber eyes, green cape and scarf, brown leather vest with satchel, glowing green gem charm. Playful roar. |
| `Atlas` | Red fox explorer, brass aviator goggles and leather cap, teal neckerchief, khaki explorer vest with scrolls, holds a glowing golden compass. Letter tiles orbit him. |
| `Bram` | Black bear chef, white chef hat, red neckerchief, cream apron, wooden spoon, carries a red heart potion. Hearts and sparkles appear. |
| `Iris` | White snowy owl, pastel rainbow-tinted wings, gold necklace, holds a prism crystal. Crescent moon glow and sparkles. |
| `Dr. Marrow` | Green turtle sage, round glasses, brown shell backpack, brown robe with red sash, wooden staff topped with a blue orb. Crescent light arc. |

Prompt template (one per state):

```
[Shared art direction] Sprite sheet of <IDENTITY>, facing right, <N> frames: <STATE BEATS>.
```

State beats (use the same beats for every playable character, adapting the prop):

- **Idle (6 frames):** gentle breathing loop. Chest rises over frames 1 to 3 and falls over 4 to 6. Slight head bob, scarf or cape sways, eyes blink on frame 5, the prop glows softly.
- **Walk (8 frames):** a full walk cycle in place: contact, down, passing, up, then the same for the other leg. Arms swing opposite to the legs. Cape and scarf trail behind.
- **Attack (8 frames):**
  - 1 to 2: anticipation, lean back, prop raised.
  - 3: swing or cast forward.
  - 4: impact pose with a big glowing letter burst or slash arc.
  - 5 to 6: follow-through.
  - 7 to 8: recover to idle pose.
- **Skill (8 frames):**
  - 1 to 2: gather energy, the prop starts glowing.
  - 3 to 5: magic circle and floating golden letters spiral around.
  - 6: release flash in the character's accent color.
  - 7 to 8: settle.
- **Hit (4 frames):**
  - 1: flinch backwards, eyes squeezed shut, white flash outline.
  - 2: knocked back further.
  - 3: wobble.
  - 4: recover.
- **Death (8 frames):**
  - 1 to 2: stagger.
  - 3 to 4: knees buckle.
  - 5 to 6: fall onto their back or side, prop drops.
  - 7: dust puff.
  - 8: lying still, faded colors (hold).
- **Victory (6 frames):** happy jump loop.
  - 1: crouch.
  - 2 to 3: jump with a fist pump or prop raised.
  - 4: peak, sparkles.
  - 5: land.
  - 6: smile toward the camera.

Character-specific accents:
- Lexi's attack releases golden letter tiles from the book.
- Fang's attack is a pounce with a claw swipe, and his skill is a green roar wave.
- Atlas's skill spins the compass, with letter tiles orbiting.
- Bram's skill lifts the heart potion and pours out hearts.
- Iris's skill spreads her wings, and the prism throws a rainbow.
- Dr. Marrow's skill raises the staff, and the blue orb pulses.

## 4. Monsters (face left)

The monster sets are Idle (6 frames), Move (8), Attack (8), Hit (4) and Death (8). Use the same beats as above.
- Move is a walk, slither, hop or float that fits the body.
- Death ends in a puff of purple ink smoke, and the creature dissolves.

| Chapter | Art name | Identity to keep | Attack idea |
|---|---|---|---|
| 1 | `Corrupted Wolf` | Dark purple-black wolf, white chest, glowing violet swirl markings, purple aura flames on paws | lunge bite with violet claw trails |
| 1 | `Thorn Crawler` | Cute green plant creature, leaf head sprout, purple eyes, thorny vine legs, purple mist | vine whip lash |
| 1 | `Shadow Spider` | Round black fuzzy spider, big purple eyes, purple swirl pattern on abdomen, green poison drips | spits green poison glob |
| 2 | `Haunted Armor` | Silver knight armor with glowing cyan eye slit, teal plume, teal ghost cape, gold-trimmed shield | sword thrust, cyan ghost fire |
| 2 | `Sand Phantom` | Golden hooded sand ghost, cyan eyes, tornado tail of sand, floating amber shards | sand whirlwind slash |
| 2 | `Cursed Knight` | Silver chibi knight, purple plume, purple eyes, round shield with violet rune, purple tattered cape | overhead sword chop with purple trail |
| 3 | `Toxic Slime` | Bright green jelly slime, glossy highlights, bubbles | body slam splash |
| 3 | `Rotten Mushroom` | Big purple mushroom cap with green spots and moss, cream body, sits on wooden letter tiles | spore cloud puff |
| 3 | `Venom Snake` | Green cobra with purple diamond pattern, red eyes, rattle tail | fang strike with green venom |
| 4 | `Flame Beast` | Orange fire lion cub, flaming mane and tail tip, small horns | fire breath cone |
| 4 | `Frost Wraith` | Light-blue hooded ice ghost, snowflakes, holds an ice letter cube | ice shard volley |
| 4 | `Thunder Spirit` | Yellow electric spirit pup on a cloud, lightning hair | lightning bolt zap |
| 5 | `Shadow Assassin` | Black hooded cat ninja, purple eyes and scarf, holds an hourglass | dash slash with afterimages |
| 5 | `Bone Crusher` | Cream skeleton beast with horns and a giant bone club, leather shoulder pad | bone club smash, dust burst |
| 5 | `Dark Scholar` | Young wizard, round glasses, navy star-pattern hat and robe, purple spellbook, floating letter blocks | purple arcane missile from the book |

## 5. Bosses (face left, larger scale)

Bosses use all five monster states, plus these three:
- **Charge (6 frames):** crouch, gather a growing aura, tremble, and glowing eyes on frames 5 to 6.
- **Special (8 frames):** a big signature attack with full-frame effects.
- **PhaseTransition (8 frames):**
  - 1 to 2: roar.
  - 3 to 5: aura explodes outward, colors deepen, small horns or crown spikes grow.
  - 6 to 8: a new angrier idle pose.

| Chapter | Art name | Identity to keep | Special attack |
|---|---|---|---|
| 1 | `Shadow Wolf` | Blue wolf with glowing cyan swirl markings, white chest, music-note letter blocks | howling sound wave with spinning letters |
| 2 | `The Lost Guardian` | Stone golem, mossy shoulders, glowing blue rune lines and eyes, huge cyan rune shield | shield bash shockwave of blue runes |
| 3 | `Poisonous Beast` | Dark green bear-dragon, purple horns and back spikes, purple glowing marks | toxic green breath flood |
| 4 | `Dark Elemental` | Black rock titan, red lava cracks, purple horns and crystals, fire, ice and lightning in its hands | triple-element storm |
| 5 | `LORD OBLIVION` | Chibi dark sorcerer king, gold crown with purple gems, purple and black robe with gold trim, crystal staff, floating purple letter blocks | erases letters: a purple black-hole orb sucks in glowing letters, then explodes |

## 6. Prompt example (copy, then change the bracketed parts)

```
Modern high-quality pixel art sprite sheet for a premium indie fantasy RPG, chibi proportions,
clean 1-pixel dark outlines, soft cel shading, limited cohesive palette, transparent background,
no text. One horizontal row of 8 square frames, 256x256 each (2048x256 total), same scale and
baseline in every frame, side three-quarter view, facing right.
Character: young scholar boy, messy brown hair, brass goggles on head, yellow scarf, teal-blue coat,
cream shirt, brown belt with pouches, dark trousers, brown boots, holding an open brown spellbook.
Animation: ATTACK. Frames 1-2 lean back raising the book, frame 3 thrusts the book forward,
frame 4 a burst of glowing golden letter tiles flies out, frames 5-6 follow-through,
frames 7-8 return to idle pose.
```

Save the result as `Assets/Art/Animations/Karakter Utama/Attack.png`, then run **Lexoria > Build Animations**.
