# VR Safety Training

A VR application prototype for industrial safety training, built in Unity 6 (6000.1) with the XR Interaction Toolkit.

## Description
The user is placed in a virtual workshop and learns basic emergency actions without any risk:
1. Pick up the red flask from the workbench.
2. Place it into the holder (the indicator turns green).
3. Find the emergency stop button and press it. A rotating red beacon turns on and the room is filled with red alarm light.
4. Take the fire extinguisher and put out the fire by spraying it for a few seconds.

An in-world instruction panel and a Help button explain the task directly in VR.

## Target Platform
- PCVR (OpenXR: SteamVR / Oculus PC runtime)
- Meta Quest 2 (optional, Android build)
- Tested in the XR Interaction Simulator inside the Unity Editor

## Features
- Teleportation locomotion
- Grabbing objects (XR Grab Interactable) and snapping into a holder (XR Socket Interactor)
- Interactive emergency button (XR Simple Interactable) with alarm beacon, beam cones and red alarm lighting
- Fire (particle system) that can be put out with a grabbable fire extinguisher: the spray is aimed with the controller and the fire weakens while it is hit
- World Space UI with task instructions and a Help button that shows or hides a hint
- PBR materials, lighting, LOD Group, Static Batching, Occlusion Culling

## Controls
| Action | Control |
|---|---|
| Teleportation | Left thumbstick (push forward, release to teleport) |
| Grab objects (flask, fire extinguisher) / press the emergency button | Grip (Select) |
| Spray the fire extinguisher | Hold Trigger (Activate) while holding the extinguisher |
| Press UI buttons (Help) | Trigger (UI Press) |

Simulator: hold the key shown in the on-screen hint to switch between the left and right hand, use the mouse to look around and aim.

## How to Run
### System Requirements
- Windows 10/11, 64-bit
- GPU: GTX 1060 or better, 8 GB RAM
- VR headset with an OpenXR runtime (SteamVR or Oculus PC), or Meta Quest 2

### Installation
1. Download `VRSafetyTraining_v1.0.zip` from the [Releases](https://github.com/nikash23/vr-safety-training/releases) page.
2. Extract the archive.
3. Connect and start the headset runtime (SteamVR or Oculus).
4. Run `VR Safety Training.exe`.

### Run from source
1. Install Unity 6000.1.11f1 (Unity 6.1).
2. Clone the repository and open the folder in Unity Hub.
3. Open the scene `Assets/Scenes/Workshop.unity` and press Play (the XR Interaction Simulator is included in the scene).

## Project Structure
- `Assets/Scenes` - the Workshop scene
- `Assets/Scripts` - project scripts (`EmergencyButton`, `AlarmAtmosphere`, `BeamCone`, `Rotator`, `FlaskSocketFeedback`, `HelpToggle`, `Fire`, `FireExtinguisher`)
- `Assets/Materials`, `Assets/Textures` - PBR materials and textures
- `SDD.md` - Software Design Document

## Optimization
LOD Group on the machine, Static Batching for static geometry, Occlusion Culling, baked lighting. In the editor the scene runs at 120+ FPS (CPU about 8 ms per frame).

## Assets and Credits
- Textures: ambientCG (CC0)
- Alarm and extinguisher spray sounds: <source and license>

## Author
<Your Name>, <Group>