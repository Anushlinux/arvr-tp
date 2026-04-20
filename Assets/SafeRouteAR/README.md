# SafeRoute AR

SafeRoute AR is a Unity + AR Foundation Android AR evacuation simulator. The app lets a user place a tabletop 10x10 building grid on a detected horizontal plane, edit cells as walls, exits, people, fire, or smoke, and run a fire-aware evacuation simulation. Routes recalculate as fire spreads.

## 1. Install Required Packages

Use Unity 2022.3 LTS.

This repo includes `Packages/manifest.json` with:

- `com.unity.xr.arfoundation` `5.1.5`
- `com.unity.xr.arcore` `5.1.5`
- `com.unity.xr.management` `4.4.1`
- `com.unity.ugui` `1.0.0`

Exact package setup:

1. Open `/Users/bhaskarpandit/Documents/arvr-tp` in Unity Hub as a Unity project.
2. Use Unity `2022.3 LTS`.
3. Wait for Unity Package Manager to restore packages from `Packages/manifest.json`.
4. Open `Window > Package Manager`.
5. Confirm these packages are installed:
   - AR Foundation
   - Google ARCore XR Plugin
   - XR Plugin Management
   - Unity UI
6. If any package is missing, install it from Package Manager using the package names above.
7. Let Unity finish compiling before running the scene setup menu.

No paid assets, Vuforia, React Native, web APIs, TextMeshPro dependency, or Asset Store packages are used.

## 2. Set Up The Unity Scene

Recommended automatic setup:

1. Open or create a Unity scene.
2. Run `Tools > SafeRoute AR > Setup Scene`.
3. The menu creates and wires:
   - `AR Session`
   - `XR Origin`
   - `Camera Offset`
   - `AR Camera`
   - `ARInputManager`
   - `ARRaycastManager`
   - `ARPlaneManager`
   - `ARAnchorManager`
   - `EventSystem`
   - `SafeRouteAR Canvas`
   - `SafeRouteAR Manager`
4. Save the scene as `Assets/SafeRouteAR/SafeRouteAR.unity`.
5. Add the saved scene to `File > Build Settings > Scenes In Build`.

Manual setup, only if the menu fails:

1. Create `AR Session`.
2. Create `XR Origin`.
3. Under `XR Origin`, create a `Camera Offset` child.
4. Under `Camera Offset`, create an `AR Camera`.
5. Add these components to `XR Origin`:
   - `ARInputManager`
   - `ARRaycastManager`
   - `ARPlaneManager`
   - `ARAnchorManager`
6. Add these components to `AR Camera`:
   - `Camera`
   - `AudioListener`
   - `ARCameraManager`
   - `ARCameraBackground`
7. Assign the AR Camera and Camera Offset on the `XR Origin` component.
8. Create an `EventSystem`.
9. Create a Canvas in `Screen Space - Overlay` mode with `CanvasScaler` and `GraphicRaycaster`.
10. Create an empty GameObject named `SafeRouteAR Manager`.
11. Add these scripts to it:
    - `GridManager`
    - `ARGridPlacement`
    - `PathVisualizer`
    - `FireSimulator`
    - `SafeRouteUI`
    - `DemoLayoutLoader`
    - `InputController`
    - `EditorFallbackController`
12. Assign references in the Inspector:
    - `ARGridPlacement`: `ARRaycastManager`, `ARPlaneManager`, `ARAnchorManager`, `GridManager`, `FireSimulator`, `SafeRouteUI`
    - `InputController`: AR Camera, `GridManager`, `ARGridPlacement`
    - `GridManager`: `SafeRouteUI`, `FireSimulator`, `PathVisualizer`
    - `PathVisualizer`: `GridManager`, `SafeRouteUI`
    - `FireSimulator`: `GridManager`, `PathVisualizer`, `SafeRouteUI`
    - `SafeRouteUI`: Canvas plus all SafeRoute components
    - `DemoLayoutLoader`: `GridManager`, `FireSimulator`, `PathVisualizer`, `SafeRouteUI`
    - `EditorFallbackController`: `GridManager`, `SafeRouteUI`

Most runtime scripts also auto-find missing references with `FindObjectOfType`, so the app is tolerant of small assignment mistakes. Explicit assignments are still recommended for the final demo.

## 3. Build To Android

1. Connect an ARCore-supported Android phone.
2. In Unity, open `File > Build Settings`.
3. Select `Android`.
4. Click `Switch Platform`.
5. Add `Assets/SafeRouteAR/SafeRouteAR.unity` to `Scenes In Build`.
6. Open `Edit > Project Settings > XR Plug-in Management`.
7. Select the Android tab.
8. Enable `ARCore`.
9. Open `Edit > Project Settings > Player > Android`.
10. Use these recommended settings:
    - Minimum API Level: Android 7.0/API 24 or higher
    - Target Architectures: ARM64
    - Scripting Backend: IL2CPP
    - Internet Access: Auto
    - Graphics APIs: Auto, or remove Vulkan if the target phone has AR rendering problems
11. Confirm the scene camera is the `AR Camera`.
12. Click `Build And Run`.

Unity/ARCore should add the required camera permission automatically. If Android asks for camera permission on first launch, allow it.

## 4. Run The Demo On Phone

1. Launch the app on an ARCore-supported Android phone.
2. Move the phone slowly over a textured table or floor in good lighting.
3. When tracking is ready, tap the flat surface to place the 10x10 grid.
4. Tap `Load Demo Layout`.
5. Tap `Run Simulation`.
6. Point out the cyan route lines from each person to the safest reachable exit.
7. Wait two seconds or tap `Step Fire`.
8. Explain that fire and walls block movement, smoke costs more, and cells beside fire are risky.
9. Show that routes recalculate after fire spreads.
10. Tap `Show Heat Map` to show risky cells.
11. Tap `Pause Simulation`, then edit a wall, fire, smoke, person, or exit cell to show replanning.
12. Tap `Reposition Grid` to clear and place the AR grid again.

## 5. Use Editor Fallback Mode

The Editor fallback lets you test without a phone camera.

1. Open the SafeRoute scene in Unity.
2. Press Play.
3. Press `G`, or click `Spawn Editor Grid`.
4. A grid appears at world origin.
5. Use the mouse to click cells and edit them.
6. Use `Load Demo Layout`, `Run Simulation`, `Step Fire`, `Pause Simulation`, `Clear Paths`, and `Show Heat Map` exactly like the phone build.
7. If mouse clicks do not hit the grid, select the Scene/Game camera and make sure it can see world origin.

## Simulation Rules

- Movement is 4-directional only.
- Empty, Person, and Exit cells cost `1`.
- Smoke costs `5`.
- Cells adjacent to fire add `+8`.
- Walls and fire are blocked.
- Each person gets the lowest-cost reachable route to any exit.
- Fire spreads to neighboring non-wall, non-exit cells.
- Fire reaching a person marks that person as lost/trapped visually.
- More than 5 people cannot be placed.

## Common Build Issues

- `AR Foundation namespace not found`: wait for package restore, then reopen Unity.
- `XR Origin type not found`: confirm AR Foundation 5.1 is installed.
- `ARCore loader not selected`: enable `ARCore` in XR Plug-in Management under the Android tab.
- Android build fails for architecture: use IL2CPP and ARM64.
- App opens but shows no camera feed: confirm `ARCameraManager` and `ARCameraBackground` are on the AR Camera.
- Device says AR is unsupported: use an ARCore-supported phone and update Google Play Services for AR.
- Plane taps do nothing: use a textured horizontal surface and good lighting.
- UI taps also edit cells: confirm the scene has an `EventSystem` and the Canvas has a `GraphicRaycaster`.
- Editor mouse cannot edit cells: spawn the fallback grid first and make sure the camera sees the grid.

## Important Scripts

- `GridManager`: grid creation, cell editing, materials, heat map.
- `Pathfinding`: standalone A* implementation.
- `PathVisualizer`: per-person route lines.
- `FireSimulator`: step and automatic fire spread.
- `ARGridPlacement`: AR Foundation plane raycast placement and anchoring.
- `InputController`: touch/mouse input with UI hit blocking.
- `EditorFallbackController`: non-AR test mode.
- `SafeRouteUI`: runtime-generated mobile UI.
