# DeepwingMovement

Gorilla Tag style ape movement for Unity. You have no walking stick: you push yourself around with your hands.

Made with Unity **6000.5.6f1**, URP and OpenXR, for Meta Quest.

## Try it

1. Open the project in Unity 6000.5.6f1 and let it download the packages.
2. Open `Assets/Movement/MovementScene.unity`.
3. Connect a headset and press **Play**.

The test room has a floor, walls, steps and a pillar. The orange balls show where your hands are.

## How to move

| You want to | Do this |
|---|---|
| Walk | Put your hands on the floor and push down and back |
| Jump | Push hard and fast |
| Climb | Press your hand on a ledge and pull yourself up |
| Wall run | Push off a wall with one hand, then the other, while moving |
| Turn | Right stick left or right |

## What is in the project

| File | What it does |
|---|---|
| `Assets/Movement/Gorilla Player.prefab` | The ready-made player: camera, controllers, colliders and scripts |
| `Assets/Movement/Official/Player.cs` | The core movement (Another Axiom's GorillaLocomotion) |
| `Assets/Movement/Official/Surface.cs` | Add to an object to make hands slide on it |
| `Assets/Movement/OfficialHands.cs` | Reads the controllers and handles turning |
| `Assets/Movement/GorillaHands.cs` | Head and hand positions for your own scripts |
| `Assets/Movement/GameSettings.cs` | Saved settings, including turn mode and turn speed |
| `Assets/Movement/ApeAssist.cs` | Makes movement easier (added to the player when the game starts) |
| `Assets/Movement/Editor/SceneSetup.cs` | The script that built the test room |

## What was changed from the original

- **Teleport fix:** `InitializeValues()` now clears the stored speed, so a teleported player does not keep flying.
- **Easier movement:** `ApeAssist` gives longer jumps, lighter gravity on walls and an extra hop off a wall.
- **Vibration:** one short tap in the controller when that hand lands on something.

## Tuning

`ApeAssist` settings:

| Setting | Value | Meaning |
|---|---|---|
| `boost` | 1.2 | Jump strength |
| `topSpeed` | 6.8 | Fastest jump, in metres per second |
| `pushNeeded` | 0.25 | How fast you must move before a push launches you |
| `gravity` | 1 | Share of normal gravity |
| `wallGravity` | 0.25 | Share of gravity while wall running |
| `wallHop` | 1.3 | Extra lift when you push off a wall |

`ApeAssist` replaces the jump values saved on the prefab (`jumpMultiplier`, `maxJumpSpeed`, `velocityLimit`) when the game starts, so change them in `ApeAssist.cs`.

On the `Player` component: `maxArmLength` is 1.05 (stops very long arms from reaching further).

Turning is snap by default, 45 degrees a step. To change it from your own menu:

```csharp
GameSettings.TurnMode = GameSettings.Smooth;   // Snap, Smooth or NoTurn
GameSettings.TurnSpeed = 4;                    // 1 to 5
```

## Use it in your own game

1. Copy the `Assets/Movement` folder into your project, and install the **Input System** and **OpenXR** packages.
2. Drag `Gorilla Player.prefab` into your scene and delete the old camera.
3. Give everything you can push off a collider on the **Default** layer. The player itself is on **Ignore Raycast**.

To teleport the player, move it and then reset the movement:

```csharp
var player = GorillaLocomotion.Player.Instance;
player.transform.position = target;
player.leftHandFollower.position = player.leftHandTransform.position;
player.rightHandFollower.position = player.rightHandTransform.position;
Physics.SyncTransforms();
player.InitializeValues();
```

## Status

Checked in the Unity editor with a simulated push. This standalone project has not been tried on a headset yet.

## Credits and license

The core movement is [GorillaLocomotion](https://github.com/Another-Axiom/GorillaLocomotion) by Another Axiom, under the MIT license. The license notice is in `THIRD-PARTY-LICENSE-GorillaLocomotion.txt`; keep it with any copy or build.
