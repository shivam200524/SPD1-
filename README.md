# SPD1-
SPD1 – Next Generation Open World Android Game

- Engine: **Unity 6.3 LTS**, version `6000.3.31f1`
- Rendering: Universal Render Pipeline (URP) 17.3, mobile settings
- Android: IL2CPP, 64-bit ARM, Android 7.1 (API 25) or newer, landscape

## What works now

Step 1 is the project setup and the first playable character:

- Walk, run, sprint and jump, with acceleration, slopes and steps
- On-screen joystick, camera drag area, Jump and Sprint buttons
- Third-person camera that moves closer when a wall is in the way
- A small test area with ramps, steps, boxes and a wall

The character is made of simple shapes and has no animations yet. There is no city, vehicle, NPC,
door, day and night cycle, or save system yet.

**Test status:** the scripts compile against the Unity 6000.3.31f1 libraries. The project has not
been opened in Unity, built into an APK, or run on a phone yet.

## Where every file belongs

| Path | Purpose |
|---|---|
| `Assets/SPD1/Scenes/Main.unity` | The only scene. It holds one object, `Game Bootstrap`. |
| `Assets/SPD1/Scripts/Core/GameBootstrap.cs` | Creates the light, test area, controls, player and camera when the game starts. |
| `Assets/SPD1/Scripts/Core/TestGround.cs` | The temporary test area. |
| `Assets/SPD1/Scripts/Core/PrimitiveFactory.cs` | Makes the simple placeholder shapes. |
| `Assets/SPD1/Scripts/Player/ThirdPersonController.cs` | Player movement. |
| `Assets/SPD1/Scripts/Player/PlayerMovementSettings.cs` | Speed, jump and gravity values. Change these to tune the feel. |
| `Assets/SPD1/Scripts/CameraSystem/ThirdPersonCamera.cs` | Third-person camera. |
| `Assets/SPD1/Scripts/Controls/IPlayerInput.cs` | What gameplay code can ask of the controls. |
| `Assets/SPD1/Scripts/Controls/TouchControlsFactory.cs` | Builds the on-screen controls. |
| `Assets/SPD1/Scripts/Controls/` (other files) | Joystick, camera drag area, buttons and notch handling. |
| `Assets/SPD1/Materials/` | Colours for the ground, obstacles and player. |
| `Assets/SPD1/Editor/AndroidBuild.cs` | Command-line APK build for automation. |
| `Assets/Settings/` | URP mobile settings, from Unity's own project template. |
| `Packages/manifest.json` | Unity packages the project needs. Unity downloads them by itself. |
| `ProjectSettings/` | Unity version, Android and quality settings. |

Every file in `Assets` has a matching `.meta` file. Keep the two together when moving or renaming,
because Unity uses the `.meta` file to connect scripts, materials and scenes.

Later steps add these folders under `Assets/SPD1/Scripts`: `World`, `Vehicles`, `NPC`,
`Interaction`, `SaveSystem` and `UI`.

## Building the APK

Without a computer, use
[Unity Build Automation](https://docs.unity.com/en-us/build-automation) in a phone browser. It reads
the Unity version from `ProjectSettings/ProjectVersion.txt` and the scene from
`ProjectSettings/EditorBuildSettings.asset`, so it needs no custom build method.

On a machine with a licensed Unity Editor:

```
Unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod SPD1.EditorTools.AndroidBuild.BuildApk
```

The APK is written to `Builds/Android/SPD1.apk`.
