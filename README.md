<h1 align="center">
    raylib.art
</h1>

<p align="center">
     <i>Raylib for Arturo: 2D & 3D graphics, sprites,<br>sounds, physics, shaders & more!</i>
     <br><br>
     <img src="https://img.shields.io/github/license/drkameleon/raylib.art?style=for-the-badge">
    <a href="https://github.com/arturo-lang/arturo" style="text-decoration: none; display: inline-block;"><img src="https://img.shields.io/badge/language-Arturo-6A156B.svg?style=for-the-badge" alt="Language"/></a>
    <img src="https://img.shields.io/github/actions/workflow/status/drkameleon/raylib.art/ci.yaml?branch=main&style=for-the-badge">
</p>


<p align="center"><img width="90%" align="center" src="screenshots/examples.gif"/></p>

--- 
 
<!--ts-->

* [What does this package do?](#what-does-this-package-do)
* [How do I use it?](#how-do-i-use-it)
   - [Get raylib](#get-raylib)
   - [Your first scene](#your-first-scene)
   - [Drawing things](#drawing-things)
   - [Moving things](#moving-things)
   - [Big pixels](#big-pixels)
   - [Listening](#listening)
   - [Events](#events)
   - [Touching things](#touching-things)
   - [Letting things fall](#letting-things-fall)
   - [Textures, fonts & sounds](#textures-fonts--sounds)
   - [Shaders](#shaders)
   - [Raylib, as it is](#raylib-as-it-is)
   - [When something goes wrong](#when-something-goes-wrong)
* [Examples](#examples)
* [Reference](#reference)
   - [The scene](#the-scene)
      - [scene](#scene)
      - [stop](#stop)
   - [Time & screen](#time--screen)
      - [delta](#delta)
      - [elapsed](#elapsed)
      - [fps](#fps)
      - [width](#width)
      - [height](#height)
      - [title](#title)
      - [fullscreen](#fullscreen)
      - [fullscreen?](#fullscreen-1)
   - [Input](#input)
      - [down?](#down)
      - [pressed?](#pressed)
      - [released?](#released)
      - [mouse](#mouse)
      - [motion](#motion)
      - [mouse?](#mouse-1)
      - [gamepads](#gamepads)
      - [stick](#stick)
      - [wheel](#wheel)
      - [pointer](#pointer)
      - [typed](#typed)
      - [dropped](#dropped)
   - [Events](#events-1)
      - [pressed](#pressed-1)
      - [released](#released-1)
      - [touched](#touched)
      - [ended](#ended)
   - [Drawing](#drawing)
      - [background](#background)
      - [circle](#circle)
      - [ellipse](#ellipse)
      - [box](#box)
      - [line](#line)
      - [polygon](#polygon)
      - [label](#label)
      - [measure](#measure)
      - [sprite](#sprite)
   - [Transformations](#transformations)
      - [moved](#moved)
      - [turned](#turned)
      - [scaled](#scaled)
      - [view](#view)
      - [clipped](#clipped)
      - [blended](#blended)
      - [onto](#onto)
      - [shaded](#shaded)
   - [3D](#3d)
      - [camera](#camera)
      - [cube](#cube)
      - [figure](#figure)
      - [sphere](#sphere)
      - [cylinder](#cylinder)
      - [grid](#grid)
   - [Collisions](#collisions)
      - [touching?](#touching)
   - [Physics](#physics)
      - [body](#body)
      - [simulate](#simulate)
   - [The screen](#the-screen)
      - [pixel](#pixel)
      - [screenshot](#screenshot)
   - [Resources](#resources)
      - [texture](#texture)
      - [paint](#paint)
      - [canvas](#canvas)
      - [font](#font)
      - [model](#model)
      - [shader](#shader)
      - [uniform](#uniform)
      - [sound](#sound)
      - [tone](#tone)
      - [play](#play)
      - [playing?](#playing)
      - [hush](#hush)
* [License](#license)   

<!--te-->
 
---

### What does this package do?

It lets you open a window and... draw anything in it: shapes, text, pixel art, images, a 3D world. Move things around, listen to the keyboard & the mouse, play sounds. 

All of it, with [raylib](https://www.raylib.com) - one of the simplest & nicest game libraries out there - doing the hard work underneath. And all of it, in a way that feels like Arturo: no pointers, nothing to free, nothing to remember to close.

```arturo
import 'raylib!

scene "Hello" 640 360 [
    background #midnightblue
    circle.fill: #gold mouse\x mouse\y 30
]
```

That's it: a window, with a golden circle that follows your mouse. 

### How do I use it?

#### Get raylib

You'll need Arturo **0.11.1** (or newer) - and raylib itself, which is a C library (version **5.5** or newer):

| OS | How |
|---|---|
| macOS | `brew install raylib` |
| Linux | your distribution's package (e.g. `raylib`, on Arch) - or the `.tar.gz` from [raylib's releases](https://github.com/raysan5/raylib/releases), with its `lib` folder in your `LD_LIBRARY_PATH` |
| Windows | `raylib.dll`, from the `win64` `.zip` in [raylib's releases](https://github.com/raysan5/raylib/releases) - somewhere in your `PATH` |

> [!TIP]
> If raylib is not around, the very first `import` will tell you - with the very same hints. ;-)

#### Your first scene

Everything happens inside a `scene`: it opens the window, runs your block once per frame - until the window is closed (or there's a `stop`) - and, once it's over, cleans up after you. All the other words exist only there, inside that block:

```arturo
import 'raylib!

scene "My first scene" 800 450 [
    background #black
    label.centered width / 2 height / 2 "Hello, raylib!"
]
```

Whatever has to be done just once - e.g. load what you'll need, or decide where things start - goes in `.setup`: it runs before the very first frame, and what it sets is there for all of them:

```arturo
scene "Moving" 800 450 .setup: [
    ship: texture "ship.png"
    x: 0
] [
    background #black
    sprite ship x 200
    x: x + 2
]
```

> [!IMPORTANT]
> The scene's block runs *every* frame: an `x: 0` in there would put the ship back at the start, every single time. Where things start goes in `.setup` - or before the `scene`, if it's not something raylib has to load.

> [!NOTE]
> Every scene can take a few options: `.fps` (frames per second - 60, if you don't say so), `.resizable`, `.smooth` (antialiasing), `.hidden`, `.pixelated` (see below) - and `.frames` with `.screenshot`: to stop after that many frames, and save the last one as an image.

#### Drawing things

Shapes take their colors as options: `.fill`, `.stroke` - and how thick their outline is, with `.thickness`:

```arturo
circle.fill: #gold 100 100 40
box.stroke: #white.thickness: 3 200 60 80 80
polygon.fill: #tomato [[350 140] [400 60] [450 140]]
line.stroke: #skyblue 0 200 800 200
label.size: 30.fill: #orange 500 80 "Hi there!"
```

...and they can be `blended` with what's already there: added up (`'additive` - light, glow, fire) or multiplied (`'multiplied` - shadows, darkness):

```arturo
blended 'additive [
    loop sparks 'spark -> circle.fill: #FF800060 spark\x spark\y 8
]
```

Colors are Arturo's own (`#red`, `#FF8800`, `#FF880080` - with transparency), and so are points: just numbers. 

An option that takes a value can also be there on its own, when there's an obvious one: `circle.stroke 100 100 40` is a white outline, `box.fill.rounded 20 20 100 50` - rounded by a quarter of its shorter side, and a scene that's just `.pixelated`: 4 times bigger.

#### Moving things

Whatever's inside a `moved`, a `turned` or a `scaled` block is drawn... moved, turned or scaled - and these can be nested, of course:

```arturo
moved 400 225 [
    turned 45 * elapsed [
        box.fill: #gold neg 50 neg 50 100 100      ; (a box, turning around its center)
    ]
]
```

And whatever's inside a `clipped` block, is drawn only inside given box - anything outside it, cut off: for a panel, or a list that scrolls:

```arturo
box.stroke: #white 20 20 200 100
clipped 20 20 200 100 [
    loop.with:'i items 'item -> label 30 (30 + (25 * i) - scroll) item
]
```

As for things that move on their own, there's `delta`: the time since the previous frame. Multiply any speed by it, and things will move just as fast - no matter how fast the computer is:

```arturo
x: x + 200 * delta          ; (200 points per second)
```

And for a world bigger than the window, there's `view`: give it a point - say, where the hero is - and it's in the middle of the screen, with everything else around it. Zoom in, or out, with `.zoom` - and inside it, the `mouse` points into that world, too:

```arturo
view.zoom: 2 @[hero\x hero\y] [
    box.fill: #green 0 400 3000 40                ; (the ground: wider than the window)
    circle.fill: #gold hero\x hero\y 10
    if pressed? 'leftButton -> print mouse        ; (where it was clicked: in the world)
]
```

In 3D, it's all the same - only, inside a `camera`:

```arturo
camera [10 10 10] [0 0 0] [
    grid 10 1
    cube.fill: #red [0 1 0] 2
    sphere.stroke: #white [3 1 0] 1
]
```

...and whole models, from a file (`.glb`, `.gltf`, `.obj`, `.iqm`, `.vox`, `.m3d`) - loaded with `model`, drawn with `figure`:

```arturo
ship: model "ship.glb"                              ; (once: in .setup)

camera [10 10 10] [0 0 0] [
    figure.scale: 2.turned: 90 * elapsed ship [0 0 0]
]
```

If the model comes with animations (`.glb`, `.gltf`, `.iqm` & `.m3d` may), it knows their names - so, just say what it's `.doing`:

```arturo
robot: model "robot.glb"
print robot\animations                               ; idle walk wave

figure.doing: 'walk robot @[x 0 0]
figure.doing: 'wave.since: greeted.once robot [0 0 0]    ; (from the moment we greeted him: just once)
```

> [!TIP]
> Is the file right next to your script? Then, it's `model ./"robot.glb"`.

> [!NOTE]
> raylib 5.5 can't load an `.obj` without texture coordinates & normals (it crashes, trying): raylib 6 can - and any other format is fine, with both.

#### Big pixels

For that retro look, a scene can be `.pixelated`: everything's drawn on a smaller canvas - and then shown, that many times bigger, with every pixel sharp:

```arturo
scene "Retro" 640 360 .pixelated: 4 [         ; (a canvas of 160x90 pixels: 4 times bigger)
    background #black
    circle.fill: #gold mouse\x mouse\y 6        ; (the mouse too: in its pixels)
    label.size: 10 4 4 "SCORE 100"
]
```

`width`, `height`, the `mouse` - and `pixel`: they're all in the canvas' pixels, so nothing else has to change. (And just `.pixelated`, with no number: 4 times bigger.)

#### Listening

```arturo
if down? 'right -> x: x + 5                 ; (held down)
if pressed? 'space -> jump                  ; (just pressed: in this very frame)
if released? 'leftButton -> drop            ; (just let go)

circle mouse\x mouse\y 10
zoom: zoom + wheel
```

Keys are just their names: `'a`, `'space`, `'enter`, `'left`, `'f1`, `'leftShift`, `'kp1`... and the mouse buttons are `'leftButton`, `'rightButton` and `'middleButton`.

Gamepads too - their buttons, named as on an Xbox one: `'padA`, `'padB`, `'padX`, `'padY`, `'padUp` (& the rest of the d-pad), `'padL1`, `'padR2`, `'padStart`... and their sticks, from -1 to 1:

```arturo
if pressed? 'padA -> jump
aim: stick 'left
x: x + aim\x * 200 * delta
```

> [!TIP]
> More than one gamepad? `gamepads` tells you how many there are - and `.gamepad: 1` (or 2, or 3) picks another one: e.g. `pressed?.gamepad: 1 'padA`.

And a few more things to listen to:

```arturo
if pressed?.repeating 'down -> choice: choice + 1     ; (held down: again & again, like typing)
if down? 'rightButton -> heading: heading + motion\x   ; (how far the mouse moved)
loop dropped 'file -> pictures: pictures ++ @[texture file]     ; (files dropped on the window)
```

(As for the clipboard: that's Arturo's own `clip` & `unclip`.)

#### Events

Things that happen just once - a click, a jump, a crash - can also be *events*, like any other in Arturo. Say what should happen, in `.setup`, and that's it: no need to check for it, in every frame.

```arturo
scene "Balloons" 800 450 .setup: [
    balloons: []
    on pressed 'leftButton -> balloons: balloons ++ @[@[mouse\x mouse\y]]
    on pressed 'space -> balloons: []
] [
    background #skyblue
    loop balloons 'one -> circle.fill: #tomato one\0 one\1 20
]
```

| Event | When |
|---|---|
| `pressed 'space` | a key - or a mouse button, or a gamepad button - is pressed |
| `released 'space` | ...& let go |
| `touched ball ground` | two [bodies](#letting-things-fall) bump into each other |
| `ended intro` | a sound is over |

And so, all the rest works, too: `on.once`, for just the first time - and `off`, when that's enough:

```arturo
on.once pressed 'enter -> started?: true
off pressed 'space
```

They happen right before a frame is drawn: so, they're not for drawing - but for changing whatever the frame will draw. And once the scene is over, so are they.

While it's running, anybody else's events work as well: a task that's done, or one of your own.

> [!TIP]
> Something that goes on for as long as a key is held down? That's not an event: `if down? 'right -> x: x + 5`.

#### Touching things

Did the ball hit the paddle? Is the mouse over the button? Shapes are just blocks - a point `[x y]`, a circle `[x y radius]`, a box `[x y width height]` - and `touching?` takes any two of them:

```arturo
if touching? @[mouse\x mouse\y] @[20 20 120 40] -> label 30 30 "click me!"
if touching? @[ball\x ball\y 10] @[paddle 420 80 10] -> ball\dy: neg ball\dy
```

#### Letting things fall

Gravity, bouncing balls, crates that pile up - and topple over? Make a `body` out of each one - a circle `[x y radius]`, or a box `[x y width height]` - and let `simulate` do the rest, in every frame:

```arturo
scene "Falling" 800 450 .setup: [
    ground: body.fixed [0 400 800 50]               ; (it won't move, whatever happens)
    ball: body.bounce: 0.8 [400 50 20]
    crate: body [300 50 40 40]
    ball\dx: 120                                     ; (thrown, to the right)
] [
    simulate @[ground ball crate]

    background #black
    box.fill: #forestgreen 0 400 800 50
    circle.fill: #tomato ball\x ball\y ball\radius
    box.fill: #sienna crate\x crate\y crate\width crate\height
]
```

A body is nothing but its numbers: where it is (`x` & `y`) and how fast it goes (`dx` & `dy`, in points per second) - so, change them whenever you like, and draw it however you like. And once they've moved, each one knows what it's `touching`, and if it's `grounded?` - say, to see if it can jump.

Not gravity, but a game seen from above? `simulate.gravity: 0`.

> [!NOTE]
> Bodies don't spin, and a hundred of them or so, all bumping into each other, is fine - a thousand isn't.

#### Textures, fonts & sounds

```arturo
ship: texture "ship.png"
fancy: font.size: 48 "Inter.ttf"
boom: sound "boom.wav"
```

Textures don't even need a file - they can be pixel art, right in your code:

```arturo
ghost: texture.palette: #[o: #white x: #black] [
    ".ooo."
    "oxoxo"
    "ooooo"
    "o.o.o"
]
sprite.scale: 8 ghost 100 100
```

...or a `canvas`: a texture you draw on yourself, with `onto` - once, in `.setup`, for something that never changes (or whenever you like) - and then show, like any other:

```arturo
minimap: canvas 200 150
onto minimap [
    background #black
    loop walls 'wall -> box.fill: #gray wall\x / 10 wall\y / 10 2 2
]
sprite minimap 590 10
```

...and sounds can be made from scratch too:

```arturo
beep: tone 440 0.2                ; (440 Hz, for 0.2 seconds)
play beep
```

...while music - or anything long - can be `.streamed`: played bit by bit, as it goes (and over again, once it's over):

```arturo
theme: sound.streamed "theme.ogg"
play theme
```

> [!IMPORTANT]
> Whatever you load in a scene belongs to that scene: once it's over, it's all freed - automatically. (Try to use it in another one, and you'll get a nice error telling you so.)

#### Shaders

A shader is a little program, for the graphics card, that colors whatever's drawn through it - written in GLSL, in a file of its own:

```arturo
glow: shader "glow.fs"
uniform glow 'strength 0.8          ; (its values: numbers - a few of them - colors, or textures)

shaded glow [
    circle.fill: #white 400 300 50
]
```

#### Raylib, as it is

Something that's not a word here? All of raylib is there too - every function in `raylib.h`, `rlgl.h` & `raymath.h`, with the same name (just in camelCase) & the same arguments, along with its enums - in `raylib`, once you ask for it:

```arturo
import 'raylib!
import "raylib/native"!

scene "Raw" 800 600 [
    background #black
    raylib\drawCircleSectorLines @[400 300] 100.0 0.0 270.0 32 @[255 200 0 255]
    raylib\drawFPS 10 10
]
```

Structs are just blocks - or dictionaries: `@[400 300]` or `#[x: 400 y: 300]` for a `Vector2`, and `@[255 200 0 255]` for a `Color`.

#### When something goes wrong

Every error is one of these - and they're all there, as soon as you `import 'raylib`:

| Error | When |
|---|---|
| `raylibMissing` | raylib is not installed (or not where it can be found) |
| `raylibWindowFailed` | the window could not be opened |
| `raylibFileFailed` | a file could not be loaded - or saved |
| `raylibMisused` | a word was used where it can't be: e.g. a `circle` in `.setup`, a `cube` without a `camera`, a key that doesn't exist |

```arturo
err: try [ scene "x" 100 100 [ texture "nowhere.png" ] ]
if err\kind = raylibFileFailed -> print "no such picture!"
```

### Examples

All in the [examples](examples) folder - from the simplest, to... whole games:

| | Example | What's in it |
|---|---|---|
| 01 | [Hello](examples/01-hello.art) | a window, with something in it |
| 02 | [Shapes](examples/02-shapes.art) | circles, boxes, polygons, lines & labels - and a sun that turns |
| 03 | [Bouncing](examples/03-bouncing.art) | things that fall & bounce, at the same speed, whatever the frame rate |
| 04 | [Keyboard](examples/04-keyboard.art) | moving around, with the arrows |
| 05 | [Paint](examples/05-paint.art) | a tiny pixel-art editor: the mouse, and a texture painted live |
| 06 | [Sprites](examples/06-sprites.art) | pixel art, written down as strings: marching, waving, turning |
| 07 | [Particles](examples/07-particles.art) | fireworks: hundreds of sparks, that fall & fade |
| 08 | [Sorting](examples/08-sorting.art) | bubble sort, one comparison at a time |
| 09 | [Mandelbrot](examples/09-mandelbrot.art) | Arturo's complex numbers, a texture - and a zoom with no end |
| 10 | [3D](examples/10-3d.art) | a camera that goes round & round, and a wave of cubes |
| 11 | [Arcade](examples/11-arcade.art) | catch the stars! a score, lives, levels - and sounds |
| 12 | [Platformer](examples/12-platformer.art) | jumping from platform to platform: a sprite sheet that walks, gravity, coins - and a view that follows |
| 13 | [Robot](examples/13-robot.art) | a 3D model that walks around, and waves at you |
| 14 | [Slingshot](examples/14-slingshot.art) | pull, aim & let go: a pile of crates, and some physics |
| 15 | [Lights](examples/15-lights.art) | a dark cellar & a torch: canvases, a shader, and colors that add up |
| 16 | [Pac-Man](examples/16-pacman.art) | the good old one: a maze, four ghosts, each with a mind of its own - with the arrows, or a gamepad |

To run any of them:

```
arturo examples/09-mandelbrot.art
```

<p align="center"><img width="90%" align="center" src="screenshots/09-mandelbrot.png"/></p>

### Reference

All of these words exist only inside a `scene` - except for `scene` itself, of course.

#### The scene

##### scene

###### Description

Open a window with given title & size, and run given block - once per frame, until the window is closed: it's where every other word is.

###### Usage

<pre>
<b>scene</b> <ins>title</ins> <i>:string</i>
      <ins>width</ins> <i>:integer</i>
      <ins>height</ins> <i>:integer</i>
      <ins>action</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.setup` | *:block* | run given block once, before the first frame: what's loaded & where everything starts |
| `.fps` | *:integer* | frames per second, at most (default: 60) |
| `.resizable` | *:logical* | let the window be resized |
| `.smooth` | *:logical* | smoother edges (antialiasing - if the graphics card can) |
| `.hidden` | *:logical* | don't show the window (e.g. for tests, or no screen around) |
| `.pixelated` | *:integer*, *:logical* | draw on a smaller canvas, & show it that many times bigger: big, sharp pixels - for that retro look (`width`, `height` & the `mouse`: all in its pixels - & just `.pixelated`: 4 times) |
| `.frames` | *:integer* | stop after that many frames |
| `.screenshot` | *:string* | along with .frames: save the last one as an image |

###### Examples

```arturo
scene "Hello" 400 200 [
    background #midnightblue
    label.centered.size: 30 200 100 "Hello, raylib!"
]

scene "Moving" 400 200 .setup: [ x: 0 ] [
    background #black
    circle x 100 20
    x: (x + 2) % 400
]
```

##### stop

###### Description

End the scene, once this frame is drawn.

###### Usage

<pre>
<b>stop</b>
</pre>

###### Examples

```arturo
if pressed? 'q -> stop
```

#### Time & screen

##### delta

###### Description

Get time since the previous frame, in seconds.

###### Usage

<pre>
<b>delta</b>
</pre>

###### Returns

- *:floating*

###### Examples

```arturo
x: x + speed * delta        ; (the same speed, no matter the frame rate)
```

##### elapsed

###### Description

Get time since the scene started, in seconds.

###### Usage

<pre>
<b>elapsed</b>
</pre>

###### Returns

- *:floating*

###### Examples

```arturo
y: 100 + 50 * sin elapsed
```

##### fps

###### Description

Get current number of frames per second.

###### Usage

<pre>
<b>fps</b>
</pre>

###### Returns

- *:integer*

###### Examples

```arturo
label 10 10 ~"fps: |fps|"
```

##### width

###### Description

Get width of the window.

###### Usage

<pre>
<b>width</b>
</pre>

###### Returns

- *:integer*

###### Examples

```arturo
label.centered width / 2 height / 2 "in the middle"
```

##### height

###### Description

Get height of the window.

###### Usage

<pre>
<b>height</b>
</pre>

###### Returns

- *:integer*

###### Examples

```arturo
box 0 height - 20 width 20
```

##### title

###### Description

Give the window another title.

###### Usage

<pre>
<b>title</b> <ins>text</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Examples

```arturo
title ~"Score: |score|"
```

##### fullscreen

###### Description

Make the window take the whole screen - or go back to being a window.

###### Usage

<pre>
<b>fullscreen</b> <ins>whole</ins> <i>:logical</i>
</pre>

###### Examples

```arturo
if pressed? 'f -> fullscreen not? fullscreen?
```

##### fullscreen?

###### Description

Does the window take the whole screen?

###### Usage

<pre>
<b>fullscreen?</b>
</pre>

###### Returns

- *:logical*

###### Examples

```arturo
unless fullscreen? -> label 10 10 "press F, for the whole screen"
```

#### Input

##### down?

###### Description

Is given key (or mouse button, or gamepad button) being held down?

###### Usage

<pre>
<b>down?</b> <ins>key</ins> <i>:literal</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.gamepad` | *:integer* | for a gamepad button: which gamepad (default: 0 - the first one) |

###### Returns

- *:logical*

###### Examples

```arturo
if down? 'right -> x: x + 5
if down? 'leftButton -> circle mouse\x mouse\y 3
if down? 'padRight -> x: x + 5
```

##### pressed?

###### Description

Has given key (or mouse button, or gamepad button) just been pressed - in this very frame?

###### Usage

<pre>
<b>pressed?</b> <ins>key</ins> <i>:literal</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.gamepad` | *:integer* | for a gamepad button: which gamepad (default: 0 - the first one) |
| `.repeating` | *:logical* | ...or held down long enough, that it repeats - like when typing (for keys) |

###### Returns

- *:logical*

###### Examples

```arturo
if pressed? 'space -> jump
if pressed?.gamepad: 1 'padA -> jump        ; (on the second gamepad)
if pressed?.repeating 'down -> choice: choice + 1
```

##### released?

###### Description

Has given key (or mouse button, or gamepad button) just been released - in this very frame?

###### Usage

<pre>
<b>released?</b> <ins>key</ins> <i>:literal</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.gamepad` | *:integer* | for a gamepad button: which gamepad (default: 0 - the first one) |

###### Returns

- *:logical*

###### Examples

```arturo
if released? 'leftButton -> drop item
```

##### mouse

###### Description

Get position of the mouse (inside a `view`: where it points, in that world).

###### Usage

<pre>
<b>mouse</b>
</pre>

###### Returns

- *:dictionary*

###### Examples

```arturo
circle.fill: #red mouse\x mouse\y 10
```

##### motion

###### Description

Get how far the mouse moved, since the previous frame.

###### Usage

<pre>
<b>motion</b>
</pre>

###### Returns

- *:dictionary*

###### Examples

```arturo
if down? 'rightButton -> heading: heading + motion\x       ; (dragging: turning)
```

##### mouse?

###### Description

Is the mouse pointer shown, over the window? (see: `pointer`).

###### Usage

<pre>
<b>mouse?</b>
</pre>

###### Returns

- *:logical*

###### Examples

```arturo
if pressed? 'p -> pointer not? mouse?
```

##### gamepads

###### Description

Get how many gamepads are connected.

###### Usage

<pre>
<b>gamepads</b>
</pre>

###### Returns

- *:integer*

###### Examples

```arturo
if zero? gamepads -> label 10 10 "no gamepad? the keyboard, then!"
```

##### stick

###### Description

Get where given stick of a gamepad ('left or 'right) is pointing: from -1 to 1, left to right - & up to down.

###### Usage

<pre>
<b>stick</b> <ins>side</ins> <i>:literal</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.gamepad` | *:integer* | which gamepad (default: 0 - the first one) |

###### Returns

- *:dictionary*

###### Examples

```arturo
aim: stick 'left
x: x + aim\x * 200 * delta
```

##### wheel

###### Description

Get how much the mouse wheel has moved, since the previous frame.

###### Usage

<pre>
<b>wheel</b>
</pre>

###### Returns

- *:floating*

###### Examples

```arturo
zoom: zoom + wheel / 10
```

##### pointer

###### Description

Show the mouse pointer over the window - or hide it (see: `mouse?`).

###### Usage

<pre>
<b>pointer</b> <ins>shown</ins> <i>:logical</i>
</pre>

###### Examples

```arturo
pointer false                       ; (we'll draw our own)
circle.stroke: #white mouse\x mouse\y 8
```

##### typed

###### Description

Get whatever has been typed since the previous frame - as it was typed (e.g. for a text field).

###### Usage

<pre>
<b>typed</b>
</pre>

###### Returns

- *:string*

###### Examples

```arturo
name: name ++ typed
```

##### dropped

###### Description

Get the files dropped on the window, since the previous frame: where they are (or none).

###### Usage

<pre>
<b>dropped</b>
</pre>

###### Returns

- *:block*

###### Examples

```arturo
loop dropped 'file -> pictures: pictures ++ @[texture file]
```

#### Events

For Arturo's own `on`, `on.once` & `off` (see: [Events](#events)).

##### pressed

###### Description

The event for when given key (or mouse button, or gamepad button) is pressed.

###### Usage

<pre>
<b>pressed</b> <ins>key</ins> <i>:literal</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.gamepad` | *:integer* | for a gamepad button: which gamepad (default: 0 - the first one) |
| `.repeating` | *:logical* | ...also, again & again, if it's held down - like when typing (for keys) |

###### Returns

- *:event*

###### Examples

```arturo
on pressed 'space -> jump
on pressed.gamepad: 1 'padA -> jump          ; (on the second gamepad)
on pressed.repeating 'down -> choice: choice + 1
```

##### released

###### Description

The event for when given key (or mouse button, or gamepad button) is released.

###### Usage

<pre>
<b>released</b> <ins>key</ins> <i>:literal</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.gamepad` | *:integer* | for a gamepad button: which gamepad (default: 0 - the first one) |

###### Returns

- *:event*

###### Examples

```arturo
on released 'leftButton -> drop item
```

##### touched

###### Description

The event for when given bodies (made with [`body`](#body)) bump into each other, with [`simulate`](#simulate): once, until they're apart again.

###### Usage

<pre>
<b>touched</b> <ins>one</ins> <i>:body</i>
        <ins>other</ins> <i>:body</i>
</pre>

###### Returns

- *:event*

###### Examples

```arturo
on touched ball ground -> play thud
on.once touched hero treasure -> print "rich!"
```

##### ended

###### Description

The event for when given sound is over - or it's been `hush`ed (a `.streamed` one starts over, instead).

###### Usage

<pre>
<b>ended</b> <ins>noise</ins> <i>:loadedSound</i>
</pre>

###### Returns

- *:event*

###### Examples

```arturo
on ended intro -> play theme
```

#### Drawing

##### background

###### Description

Fill the whole window with given color.

###### Usage

<pre>
<b>background</b> <ins>tint</ins> <i>:color</i>
</pre>

###### Examples

```arturo
background #midnightblue
```

##### circle

###### Description

Draw a circle, around given point.

###### Usage

<pre>
<b>circle</b> <ins>x</ins> <i>:integer</i>, <i>:floating</i>
       <ins>y</ins> <i>:integer</i>, <i>:floating</i>
       <ins>radius</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fill` | *:color*, *:logical* | fill it with given color (default: #white, if there's no .stroke - & just `.fill`: white, too) |
| `.stroke` | *:color*, *:logical* | draw its outline with given color (just `.stroke`: white) |
| `.thickness` | *:integer*, *:floating* | thickness of the outline (default: 1) |

###### Examples

```arturo
circle.fill: #gold.stroke: #orange 100 100 30
```

##### ellipse

###### Description

Draw an ellipse, around given point - with given radius across, and down.

###### Usage

<pre>
<b>ellipse</b> <ins>x</ins> <i>:integer</i>, <i>:floating</i>
        <ins>y</ins> <i>:integer</i>, <i>:floating</i>
        <ins>radiusX</ins> <i>:integer</i>, <i>:floating</i>
        <ins>radiusY</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fill` | *:color*, *:logical* | fill it with given color (default: #white, if there's no .stroke - & just `.fill`: white, too) |
| `.stroke` | *:color*, *:logical* | draw its outline with given color (just `.stroke`: white) |
| `.thickness` | *:integer*, *:floating* | thickness of the outline (default: 1) |

###### Examples

```arturo
ellipse.fill: #orchid 200 100 80 40
```

##### box

###### Description

Draw a rectangle, with its top-left corner at given point.

###### Usage

<pre>
<b>box</b> <ins>x</ins> <i>:integer</i>, <i>:floating</i>
    <ins>y</ins> <i>:integer</i>, <i>:floating</i>
    <ins>wide</ins> <i>:integer</i>, <i>:floating</i>
    <ins>tall</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fill` | *:color*, *:logical* | fill it with given color (default: #white, if there's no .stroke - & just `.fill`: white, too) |
| `.stroke` | *:color*, *:logical* | draw its outline with given color (just `.stroke`: white) |
| `.thickness` | *:integer*, *:floating* | thickness of the outline (default: 1) |
| `.rounded` | *:integer*, *:floating*, *:logical* | round its corners, with given radius (just `.rounded`: a quarter of its shorter side) |
| `.gradient` | *:block* | fill it with two colors, fading from one to the other: from top to bottom |
| `.across` | *:logical* | ...or from left to right |

###### Examples

```arturo
box.fill: #steelblue 20 20 100 50
box.fill: #gold.rounded: 10 20 100 100 50
box.gradient: [#midnightblue #orchid] 0 0 width height
```

##### line

###### Description

Draw a line, between given points.

###### Usage

<pre>
<b>line</b> <ins>x1</ins> <i>:integer</i>, <i>:floating</i>
     <ins>y1</ins> <i>:integer</i>, <i>:floating</i>
     <ins>x2</ins> <i>:integer</i>, <i>:floating</i>
     <ins>y2</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.stroke` | *:color*, *:logical* | draw it with given color (default: #white) |
| `.thickness` | *:integer*, *:floating* | how thick it is (default: 1) |

###### Examples

```arturo
line.stroke: #red.thickness: 3 0 0 width height
```

##### polygon

###### Description

Draw a polygon, with given corners - convex, or a star: as long as its middle sees them all.

###### Usage

<pre>
<b>polygon</b> <ins>points</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fill` | *:color*, *:logical* | fill it with given color (default: #white, if there's no .stroke - & just `.fill`: white, too) |
| `.stroke` | *:color*, *:logical* | draw its outline with given color (just `.stroke`: white) |
| `.thickness` | *:integer*, *:floating* | thickness of the outline (default: 1) |

###### Examples

```arturo
polygon.fill: #gold [[50 10] [90 90] [10 90]]
polygon.stroke: #white.thickness: 2 [[0 0] [40 0] [40 40] [0 40]]
```

##### label

###### Description

Write given text, with its top-left corner at given point.

###### Usage

<pre>
<b>label</b> <ins>x</ins> <i>:integer</i>, <i>:floating</i>
      <ins>y</ins> <i>:integer</i>, <i>:floating</i>
      <ins>content</ins> <i>:any</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.size` | *:integer* | size of the letters (default: 20) |
| `.fill` | *:color*, *:logical* | color of the letters (default: #white) |
| `.font` | *:loadedFont* | use given font, made with `font` (default: raylib's own) |
| `.centered` | *:logical* | given point is the center of the text, not its corner (also: what it turns around) |
| `.turned` | *:integer*, *:floating* | turn it by given degrees, clockwise |

###### Examples

```arturo
label.size: 40.fill: #gold.centered width / 2 50 "Game Over"
label.turned: 90 20 20 "going down..."
```

##### measure

###### Description

Get the size given text would have, written with `label`.

###### Usage

<pre>
<b>measure</b> <ins>content</ins> <i>:any</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.size` | *:integer* | size of the letters (default: 20) |
| `.font` | *:loadedFont* | use given font, made with `font` (default: raylib's own) |

###### Returns

- *:dictionary*

###### Examples

```arturo
room: measure.size: 40 "Game Over"
box.fill: #black 10 10 room\width room\height
```

##### sprite

###### Description

Draw given texture, with its top-left corner at given point.

###### Usage

<pre>
<b>sprite</b> <ins>picture</ins> <i>:loadedTexture</i>
       <ins>x</ins> <i>:integer</i>, <i>:floating</i>
       <ins>y</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.scale` | *:integer*, *:floating* | make it bigger, or smaller (default: 1) |
| `.turned` | *:integer*, *:floating* | turn it by given degrees, clockwise |
| `.tint` | *:color* | multiply its colors by given one (default: #white = as it is) |
| `.centered` | *:logical* | given point is its center, not its corner (also: what it turns around) |
| `.part` | *:block* | only that part of it: [x y width height] - e.g. one frame of a sprite sheet |
| `.flipped` | *:logical* | mirror it, left to right (e.g. someone walking the other way) |

###### Examples

```arturo
sprite.scale: 4.centered ship x y
sprite.part: @[16 * frame, 0, 16, 16] walker x y
sprite.flipped hero x y
```

#### Transformations

##### moved

###### Description

Draw whatever's in given block, moved by given distance.

###### Usage

<pre>
<b>moved</b> <ins>x</ins> <i>:integer</i>, <i>:floating</i>
      <ins>y</ins> <i>:integer</i>, <i>:floating</i>
      <ins>action</ins> <i>:block</i>
</pre>

###### Examples

```arturo
moved 100 50 [ box 0 0 20 20 ]          ; (= box 100 50 20 20)
```

##### turned

###### Description

Draw whatever's in given block, turned around (0,0) by given degrees, clockwise.

###### Usage

<pre>
<b>turned</b> <ins>degrees</ins> <i>:integer</i>, <i>:floating</i>
       <ins>action</ins> <i>:block</i>
</pre>

###### Examples

```arturo
moved 100 100 [
    turned 45 [ box 0 0 20 20 ]         ; (turned around its corner)
]
```

##### scaled

###### Description

Draw whatever's in given block, bigger or smaller by given factor.

###### Usage

<pre>
<b>scaled</b> <ins>factor</ins> <i>:integer</i>, <i>:floating</i>
       <ins>action</ins> <i>:block</i>
</pre>

###### Examples

```arturo
scaled 2 [ circle 10 10 5 ]             ; (= circle 20 20 10)
```

##### view

###### Description

Look at given point of a bigger world: it's in the middle of the screen, with whatever's in given block around it - & the `mouse`, too: it's where it points, in that world.

###### Usage

<pre>
<b>view</b> <ins>at</ins> <i>:block</i>
     <ins>action</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.zoom` | *:integer*, *:floating* | bigger, or smaller (default: 1) |
| `.turned` | *:integer*, *:floating* | the world, turned by given degrees - clockwise |

###### Examples

```arturo
view.zoom: 2 @[hero\x hero\y] [
    box.fill: #green 0 400 2000 40       ; (the ground: wider than the screen)
    circle.fill: #gold hero\x hero\y 10
]
```

##### clipped

###### Description

Draw whatever's in given block - only inside given box: anything outside it, is cut off (the box: on the screen - wherever things are moved).

###### Usage

<pre>
<b>clipped</b> <ins>x</ins> <i>:integer</i>, <i>:floating</i>
        <ins>y</ins> <i>:integer</i>, <i>:floating</i>
        <ins>width</ins> <i>:integer</i>, <i>:floating</i>
        <ins>height</ins> <i>:integer</i>, <i>:floating</i>
        <ins>action</ins> <i>:block</i>
</pre>

###### Examples

```arturo
box.stroke: #white 20 20 200 100
clipped 20 20 200 100 [
    label 30 30 story               ; (whatever doesn't fit: cut off)
]
```

##### blended

###### Description

Draw whatever's in given block, blended with what's already there - given way: 'additive (adding up: light, glow, fire) or 'multiplied (darkening: shadows).

###### Usage

<pre>
<b>blended</b> <ins>way</ins> <i>:integer</i>, <i>:floating</i>
        <ins>action</ins> <i>:block</i>
</pre>

###### Examples

```arturo
blended 'additive [
    loop sparks 'spark -> circle.fill: #FF800060 spark\x spark\y 8
]
```

##### onto

###### Description

Draw whatever's in given block on given canvas (see: `canvas`), instead of the screen - in a frame, or once in .setup: it's kept, until drawn over.

###### Usage

<pre>
<b>onto</b> <ins>sheet</ins> <i>:loadedTexture</i>
     <ins>action</ins> <i>:block</i>
</pre>

###### Examples

```arturo
onto minimap [
    background #black
    loop walls 'wall -> box.fill: #gray wall\x / 10 wall\y / 10 2 2
]
```

##### shaded

###### Description

Draw whatever's in given block through given shader (see: `shader`).

###### Usage

<pre>
<b>shaded</b> <ins>shader</ins> <i>:loadedShader</i>
       <ins>action</ins> <i>:block</i>
</pre>

###### Examples

```arturo
shaded glow [
    circle.fill: #white 400 300 50
]
```

#### 3D

##### camera

###### Description

Draw whatever's in given block in 3D, as seen from given point, looking at the other one.

###### Usage

<pre>
<b>camera</b> <ins>eye</ins> <i>:block</i>
       <ins>target</ins> <i>:block</i>
       <ins>action</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fov` | *:integer*, *:floating* | field of view, in degrees (default: 45) |
| `.orthographic` | *:logical* | no perspective: far is as big as near |

###### Examples

```arturo
camera [10 10 10] [0 0 0] [
    grid 10 1
    cube.fill: #tomato [0 1 0] 2
]
```

##### cube

###### Description

Draw a cube (or any box) in 3D, around given point - inside a `camera`.

###### Usage

<pre>
<b>cube</b> <ins>position</ins> <i>:block</i>
     <ins>side</ins> <i>:integer</i>, <i>:floating</i>, <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fill` | *:color*, *:logical* | fill it with given color (default: #white, if there's no .stroke - & just `.fill`: white, too) |
| `.stroke` | *:color*, *:logical* | draw its edges with given color (just `.stroke`: white) |

###### Examples

```arturo
cube.fill: #tomato.stroke: #maroon [0 1 0] 2
cube.fill: #steelblue [3 0.5 0] [1 1 4]       ; (width, height, length)
```

##### figure

###### Description

Draw given model (made with `model`) in 3D, at given point - inside a `camera`.

###### Usage

<pre>
<b>figure</b> <ins>shape</ins> <i>:loadedModel</i>
       <ins>position</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.scale` | *:integer*, *:floating*, *:block* | make it bigger, or smaller - or [x y z]: differently, on every side (default: 1) |
| `.turned` | *:integer*, *:floating* | turn it by given degrees, around its vertical axis |
| `.tint` | *:color* | multiply its colors by given one (default: #white = as it is) |
| `.wires` | *:logical* | just its wires |
| `.doing` | *:literal*, *:string*, *:integer* | one of its animations, by name - or number (without it: the way it was left) |
| `.speed` | *:integer*, *:floating* | ...faster, or slower (default: 1) |
| `.since` | *:integer*, *:floating* | ...when it started (default: 0 - see: `elapsed`) |
| `.once` | *:logical* | ...just once: & then, it stays there |

###### Examples

```arturo
figure ship [0 0 0]
figure.scale: 2.turned: 90 * elapsed ship [3 0 0]
figure.doing: 'walk robot @[x 0 0]
figure.doing: 'jump.since: jumped.once robot [0 0 0]
```

##### sphere

###### Description

Draw a sphere in 3D, around given point - inside a `camera`.

###### Usage

<pre>
<b>sphere</b> <ins>position</ins> <i>:block</i>
       <ins>radius</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fill` | *:color*, *:logical* | fill it with given color (default: #white, if there's no .stroke - & just `.fill`: white, too) |
| `.stroke` | *:color*, *:logical* | draw its wires with given color (just `.stroke`: white) |

###### Examples

```arturo
sphere.fill: #gold [0 2 0] 1
```

##### cylinder

###### Description

Draw a cylinder in 3D, standing on given point - inside a `camera`.

###### Usage

<pre>
<b>cylinder</b> <ins>position</ins> <i>:block</i>
         <ins>radius</ins> <i>:integer</i>, <i>:floating</i>
         <ins>tall</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fill` | *:color*, *:logical* | fill it with given color (default: #white, if there's no .stroke - & just `.fill`: white, too) |
| `.stroke` | *:color*, *:logical* | draw its wires with given color (just `.stroke`: white) |
| `.top` | *:integer*, *:floating* | a different radius at the top (e.g. 0: a cone) |

###### Examples

```arturo
cylinder.fill: #sienna [0 0 0] 0.3 2
cylinder.fill: #forestgreen.top: 0 [0 2 0] 1.5 3     ; (a cone, on top: a tree!)
```

##### grid

###### Description

Draw a grid on the ground, with given number of squares & their size - inside a `camera`.

###### Usage

<pre>
<b>grid</b> <ins>slices</ins> <i>:integer</i>
     <ins>spacing</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Examples

```arturo
grid 10 1
```

#### Collisions

##### touching?

###### Description

Do given shapes touch? each one: a point [x y], a circle [x y radius] - or a box [x y width height].

###### Usage

<pre>
<b>touching?</b> <ins>one</ins> <i>:block</i>
          <ins>other</ins> <i>:block</i>
</pre>

###### Returns

- *:logical*

###### Examples

```arturo
if touching? @[mouse\x mouse\y] @[x y 40 40] -> print "got it!"
if touching? @[x y 40 40] @[enemy\x enemy\y 30 30] -> lives: lives - 1
if touching? @[ball\x ball\y 10] @[paddle 420 80 10] -> bounce
```

#### Physics

##### body

###### Description

Make something that falls, slides, bounces & bumps into others, with `simulate`: a circle [x y radius] - or a box [x y width height]. It has an `x` & a `y` (a box: of its top-left corner), a `dx` & a `dy` (its speed: points per second), a `radius` - or a `width` & `height`; after `simulate`, what it's `touching` - & if it's `grounded?`.

###### Usage

<pre>
<b>body</b> <ins>shape</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.fixed` | *:logical* | it never moves, whatever bumps into it: the ground, a wall |
| `.bounce` | *:integer*, *:floating* | how much of its speed it keeps, when it hits something: from 0 to 1 (default: 0) |
| `.friction` | *:integer*, *:floating* | how fast it stops, sliding: from 0 - ice! - to 1 (default: 0.3) |
| `.weight` | *:integer*, *:floating* | how hard it is to push (default: as much as its area) |

###### Returns

- *:body*

###### Examples

```arturo
ground: body.fixed [0 400 800 50]
ball: body.bounce: 0.8 [400 50 20]
ball\dx: 200                        ; (thrown, to the right)
```

##### simulate

###### Description

Let time go by, for given bodies (made with `body`): they fall, slide, bounce & push each other around - until the next frame.

###### Usage

<pre>
<b>simulate</b> <ins>bodies</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.gravity` | *:integer*, *:floating* | how fast they fall (default: 900 - with 0: seen from above, nothing does) |
| `.seconds` | *:integer*, *:floating* | how much time goes by (default: `delta`) |

###### Examples

```arturo
simulate @[ground ball crate]
circle ball\x ball\y ball\radius
box crate\x crate\y crate\width crate\height
```

#### The screen

##### pixel

###### Description

Get color at given point of the window, as drawn so far.

###### Usage

<pre>
<b>pixel</b> <ins>x</ins> <i>:integer</i>, <i>:floating</i>
      <ins>y</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Returns

- *:color*

###### Examples

```arturo
under: pixel mouse\x mouse\y
```

##### screenshot

###### Description

Save the window, as drawn so far, as an image (.png, .bmp, .qoi...).

###### Usage

<pre>
<b>screenshot</b> <ins>file</ins> <i>:string</i>
</pre>

###### Examples

```arturo
if pressed? 'p -> screenshot "shot.png"
```

#### Resources

##### texture

###### Description

Load an image file as a texture - or make one from given rows of colors.

###### Usage

<pre>
<b>texture</b> <ins>source</ins> <i>:string</i>, <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.palette` | *:dictionary* | rows are strings: each character is a color (anything else: transparent) |

###### Returns

- *:loadedTexture*

###### Examples

```arturo
ship: texture "ship.png"
flag: texture [[#blue #white #red]]
ghost: texture.palette: #[o: #white x: #black] [
    ".ooo."
    "oxoxo"
    "ooooo"
    "o.o.o"
]
```

##### paint

###### Description

Replace every pixel of given texture, with given rows of colors.

###### Usage

<pre>
<b>paint</b> <ins>picture</ins> <i>:loadedTexture</i>
      <ins>source</ins> <i>:block</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.palette` | *:dictionary* | rows are strings: each character is a color (anything else: transparent) |

###### Examples

```arturo
board: texture [[#black #black] [#black #black]]
paint board [[#white #black] [#black #white]]
```

##### canvas

###### Description

Make a canvas of given size: a texture to draw on, with `onto` - & to show, like any other, with `sprite`.

###### Usage

<pre>
<b>canvas</b> <ins>wide</ins> <i>:integer</i>
       <ins>tall</ins> <i>:integer</i>
</pre>

###### Returns

- *:loadedTexture*

###### Examples

```arturo
scene "Map" 800 600 .setup: [
    minimap: canvas 200 150
    onto minimap [ background #black ]      ; (drawn once: kept)
] [
    sprite minimap 590 10
]
```

##### font

###### Description

Load a font file (.ttf, .otf...) - to be used with `label`.

###### Usage

<pre>
<b>font</b> <ins>file</ins> <i>:string</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.size` | *:integer* | the size it'll look best at (default: 32) |

###### Returns

- *:loadedFont*

###### Examples

```arturo
fancy: font.size: 64 "Pacifico.ttf"
label.font: fancy.size: 64 10 10 "Hello!"
```

##### model

###### Description

Load a 3D model from a file (.obj, .glb, .gltf, .iqm, .vox, .m3d) - with its animations, if it has any.

###### Usage

<pre>
<b>model</b> <ins>file</ins> <i>:string</i>
</pre>

###### Returns

- *:loadedModel*

###### Examples

```arturo
ship: model "ship.glb"
figure ship [0 0 0]

robot: model "robot.glb"
print robot\animations                ; idle walk wave
figure.doing: 'walk robot [0 0 0]
```

##### shader

###### Description

Load a shader: a little program, for the graphics card, that colors whatever's drawn with it (see: `shaded`).

###### Usage

<pre>
<b>shader</b> <ins>file</ins> <i>:string</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.vertex` | *:string* | ...& one that moves its corners, too |

###### Returns

- *:loadedShader*

###### Examples

```arturo
glow: shader "glow.fs"
waves: shader.vertex: "waves.vs" "waves.fs"
```

##### uniform

###### Description

Give one of a shader's uniforms a value: a number, a few of them (2, 3 or 4: a vector), a color - or a texture.

###### Usage

<pre>
<b>uniform</b> <ins>picked</ins> <i>:loadedShader</i>
        <ins>name</ins> <i>:literal</i>, <i>:string</i>
        <ins>value</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Examples

```arturo
uniform glow 'strength 0.8
uniform glow 'center @[400 300]
uniform glow 'tint #gold
```

##### sound

###### Description

Load a sound file (.wav, .ogg, .mp3...) - or a .wav, from its bytes.

###### Usage

<pre>
<b>sound</b> <ins>source</ins> <i>:string</i>, <i>:binary</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.streamed` | *:logical* | don't load it all at once: play it bit by bit, as it goes - and over again, once it's over (for music - or anything long) |

###### Returns

- *:loadedSound*

###### Examples

```arturo
jump: sound "jump.wav"
play jump

theme: sound.streamed "theme.ogg"
```

##### tone

###### Description

Make a sound: a tone of given frequency (in Hz) & duration (in seconds).

###### Usage

<pre>
<b>tone</b> <ins>frequency</ins> <i>:integer</i>, <i>:floating</i>
     <ins>seconds</ins> <i>:integer</i>, <i>:floating</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.square` | *:logical* | a square wave, instead of a sine: like an old video game |

###### Returns

- *:loadedSound*

###### Examples

```arturo
beep: tone 880 0.1
blip: tone.square 220 0.05
```

##### play

###### Description

Play given sound (made with `sound` or `tone`).

###### Usage

<pre>
<b>play</b> <ins>noise</ins> <i>:loadedSound</i>
</pre>

###### Options

| Option | Type | Description |
|---|---|---|
| `.volume` | *:floating* | from 0.0 (silence) to 1.0 (as loud as it gets - the default) |
| `.pitch` | *:floating* | play it higher, or lower (default: 1.0 = as it is) |

###### Examples

```arturo
play.volume: 0.5 boing
play.pitch: 1.5 boing                   ; (a bit higher)
```

##### playing?

###### Description

Is given sound playing, right now?

###### Usage

<pre>
<b>playing?</b> <ins>noise</ins> <i>:loadedSound</i>
</pre>

###### Returns

- *:logical*

###### Examples

```arturo
unless playing? music -> play music
```

##### hush

###### Description

Stop given sound, if it's playing.

###### Usage

<pre>
<b>hush</b> <ins>noise</ins> <i>:loadedSound</i>
</pre>

###### Examples

```arturo
if pressed? 'm -> hush music
```

### License

MIT License

Copyright (c) 2026 Yanis Zafirópulos

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
