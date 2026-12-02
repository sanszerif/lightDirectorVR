# lightDirectorVR

An interactive Unity VR festival stage and 3DUI lighting director experience featuring dynamic moving truss rigs, multi-color stage lighting, and a functional 3D lighting console panel.

## Overview

Built in **Unity 2023.1.8f1** with **XR Interaction Toolkit (2.4.3)** and **OpenXR (1.8.2)**, `lightDirectorVR` expands on [snapConcertVR](https://github.com/sanszerif/snapConcertVR) into a full festival stage production environment controlled through 3DUI console elements.

## Key Features & Scripts

- **Scenes** (`Assets/Scenes/`):
  - `STAGE1.unity` — Main festival stage & lighting console setup.
  - `STAGE 2 IDEM.unity` — IDEM-inspired concert stage variant.
- **Stage & Lighting Prefabs** (`Assets/Prefab/`):
  - `Moving Light Truss.prefab`
  - `Multicolor Ground Stage Light.prefab`
  - `StageLight High Beam.prefab`
  - `StageLight_11_fbx.prefab`
- **3D Models & Console Assets** (`Assets/Imported Objects/`):
  - `EDM console/` (console rig & textures), `Console/`, `Stage/`, `StageLight 1/`.
- **Lighting Control Scripts** (`Assets/Scripts/`):
  - `ColourRandom.cs` (`ColourRandom`) — Cycles all stage lights across preset colors (White, Blue, Red, Green) and switches into a 3-second random HSV color mode.
  - `DropdownHandler.cs` (`DropdownHandler`) — TextMeshPro dropdown spawner for instantiating Ground Stage Lights, Truss Stage Lights, and Beam Lights on demand.
  - `ToggleLightsOnOff.cs` (`ToggleLights`) — Master toggle for enabling/disabling all stage lights.
  - `LightsUpDown.cs` (`LightsUpDownButton`) & `StageLight.cs` (`StageLight`) — Smooth eased quaternion tilt/sweep animations across `lightRows`.
  - `WaveEffect.cs` (`WaveButton`) & `WaveEffectStop.cs` (`StopButton`) — Continuous sine-wave vertical motion across light rows with instant reset to `originalPosition`.

## Tech Stack

- **Engine**: Unity `2023.1.8f1`
- **XR**: `com.unity.xr.interaction.toolkit` `2.4.3`, `com.unity.xr.openxr` `1.8.2`
- **UI**: `com.unity.textmeshpro` `3.0.6`, `com.unity.ugui`
- **Scripting**: C# (`Assets/Scripts/*.cs`)

## Getting Started

1. Open the project in **Unity Hub** using Unity **2023.1.8f1**.
2. Unity will regenerate `Library/` and restore packages from `Packages/manifest.json`.
3. Open `Assets/Scenes/STAGE1.unity` or `Assets/Scenes/STAGE 2 IDEM.unity` and enter **Play** mode to interact with the 3D lighting console.
