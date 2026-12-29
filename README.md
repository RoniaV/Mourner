# Mourner

Third-person exploration game prototype made with Unity and C#. You play as a girl who can barely see, and rings a bell to see the world around her.

![Mourner](ADD_IMAGE_OR_GIF_PATH_HERE)

*ADD_DESCRIPTION: what the GIF shows, for example the girl ringing the bell and the world appearing around her.*

The project was **canceled** and the game is unfinished. It stays public to show how I work inside a complete Unity project, not only in isolated systems.

## Project explanation

Mourner was going to be an exploration game with a mix of mystery, horror and medieval fantasy. The girl can hardly see her surroundings. Ringing her bell widens the area she sees, in color, and was also meant to reveal the enemies. The two priorities were a character that feels good to control and the visual side.

I worked on it full time for about two months (from November 2023 to January 2024). We came close to getting funding, and when it did not happen I stopped the project.

**What is in it:** the playable character with its movement, the bell and vision mechanic, and test scenes.

**What is not:** levels, enemies with behaviour, menus or final art.

## Features

### Systems working together

The player is where most of the systems meet. A state machine reads the input and drives independent components, and the bell communicates with the rest of the game through events.

```mermaid
flowchart LR
    Input[Input System] --> FSM[PlayerFSM]
    FSM --> Character[Movement, aim, jump, crouch]
    FSM --> Feedback[Animator and sounds]
    FSM --> Bell[BellManager]
    Bell -- moves --> Hand[Hand IK]
    Bell -- events --> Vision[VisionChanger]
    Vision --> Light[Lights]
```

### Player state machine

Eight states (idle, walk, run, jump, fall, crouch idle, crouch walk and bell) on top of a small generic `StateMachine<TOwner>`. Parent classes share what the states have in common: `GroundedState` for transitions and camera-relative movement, and `AirMovementState` for momentum and landing. Speeds and smoothing are tuned in ScriptableObjects.

![Character movement](ADD_IMAGE_OR_GIF_PATH_HERE)

*ADD_DESCRIPTION: what the GIF shows, for example walking, running, jumping and crouching.*

### Character built from components

Movement, gravity, jump, crouch and aim are separate components that do nothing on their own: the state machine calls them. They do not read input, so an AI could drive them too.

### Procedural IK

- **Feet:** they adapt to slopes and stairs, and the body is lowered when needed.
- **Hand:** it follows the point the player moves with the mouse to swing the bell.
- **Head:** it looks where the camera looks.

![Foot IK on stairs](ADD_IMAGE_OR_GIF_PATH_HERE)

*ADD_DESCRIPTION: what the GIF shows, for example the feet adapting to a staircase.*

### The bell and the vision

The clapper is a physics object, so the bell only rings when the player really swings it. The world is shown as a depth map, white up close and black far away, except inside a small circle around the girl. Ringing the bell grows that circle: the color comes back, hidden geometry appears with a soft edge and a light spreads from the bell, all sharing one radius. Other objects can open their own vision area when the bell rings near them.

![Bell and vision](ADD_IMAGE_OR_GIF_PATH_HERE)

*ADD_DESCRIPTION: what the GIF shows, for example the light growing after a ring.*

### Reused code and third-party tools

- Code shared with my own repositories: [Character System](https://github.com/RoniaV/Character-System) and [Unity Utils](https://github.com/RoniaV/Unity-Utils) (state machine, IK, vision clipping and camera utilities).
- Cinemachine for the cameras, the new Input System, Post Processing, ProBuilder to block out test geometry and MapMagic 2 to generate the terrain (not included in the repository).

## Where to look

| What | Where |
|---|---|
| State machine and player states | [Player/Scripts](Mourner%20Project/Assets/Player/Scripts), [FSM System](Mourner%20Project/Assets/FSM%20System/Scripts) |
| Character components | [Character System](Mourner%20Project/Assets/Character%20System/Scripts) |
| Foot, hand and head IK | [IK](Mourner%20Project/Assets/IK/Scripts) |
| Bell mechanic | [Bell System](Mourner%20Project/Assets/Bell%20System) |
| Vision and shaders | [Vision System](Mourner%20Project/Assets/Vision%20System) |

Assets are organized by system, with a subfolder for each type of asset. Third-party content is kept apart in `Assets/ThirdParty`.

## How to try it

Open the `Mourner Project` folder with Unity 2022.3.62f3 (Built-in Render Pipeline) and load `Assets/Scenes/LevelTest Scene`.

### Controls

| Action | Keyboard and mouse |
|---|---|
| Move | WASD |
| Look | Mouse |
| Run | Hold Left Shift |
| Jump | Space |
| Crouch | Hold Left Ctrl |
| Take out the bell | Hold left click |
| Swing the bell | Hold left and right click, and move the mouse |

## Third-party assets

- Free Stylized Textures, ADD_CREATOR
- Bull skull model, ADD_CREATOR (in `Assets/Enemies`)
- X Bot character and animations, Mixamo (Adobe)
- Sounds from [Freesound](https://freesound.org): hand bells by InspectorJ, footsteps by OwlStorm and voice sounds by maxmakessounds (ADD_LICENSES)

## AI Disclaimer

The game, its design and its original code are mine. The code as it was when development stopped can be seen at commit [`5f4bbff`](https://github.com/RoniaV/Mourner/tree/5f4bbff).

AI tools helped me with:

- **Comments:** the code comments.
- **Code:** formatting, cleanup and bug fixes.
- **Project cleanup:** making the project easier to read, including the removal of third-party assets.
- **README:** the English version.
- **Shaders:** I don't know shader programming, so the shaders and their related code were written with AI help. This covers RadiusClip, DepthMap, VisionChanger and VisionBubble.
