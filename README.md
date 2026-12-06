# 🔥 RescateVR: Emergency Fire Rescue Simulation

![Unity](https://img.shields.io/badge/Unity-6.3-black?logo=unity)
![Platform](https://img.shields.io/badge/Platform-Meta%20Quest-blue)
![XR](https://img.shields.io/badge/XR-OpenXR-green)
![Language](https://img.shields.io/badge/Language-C%23-purple)

**RescateVR** is an immersive Virtual Reality emergency fire rescue simulation built in **Unity 6.3** using the **XR Interaction Toolkit**, **OpenXR**, and the **Meta Quest SDK**. The player takes on the role of a first responder inside a burning building, navigating smoke-filled rooms, collecting survival equipment (fire extinguishers and first-aid kits), opening doors, extinguishing active fires, and guiding trapped victims to safety before the mission timer expires.

---

## 📑 Table of Contents
- [Gameplay Overview](#-gameplay-overview)
- [Technologies Used](#-technologies-used)
- [Project Structure](#-project-structure)
- [How to Build and Install the APK](#-how-to-build-and-install-the-apk)
- [Known Issues and Future Improvements](#-known-issues-and-future-improvements)
- [AI Tools Used](#-ai-tools-used-declaration-summary)

---

## 🎮 Gameplay Overview
- **Role:** First responder inside a burning building.
- **Objectives:**
  - Navigate smoke-filled rooms.
  - Collect survival equipment: **fire extinguishers** and **first-aid kits**.
  - Open doors to explore the building.
  - Extinguish active fires.
  - Guide trapped victims safely outside.
- **Challenge:** Complete the mission before the **timer expires**.
- **Scenes:** `Escena_Menu` (main menu) and `RescateEdificio` (mission scene).

---

## 🛠 Technologies Used
| Category | Technology |
|---|---|
| **Game Engine** | Unity 6.3 (Universal Render Pipeline - URP) |
| **VR & XR Frameworks** | XR Interaction Toolkit, OpenXR, Meta Quest SDK |
| **Programming Language** | C# |
| **3D Modeling & Assets** | Blender 4.1 |
| **UI & Audio Systems** | TextMeshPro, Unity Audio Engine (2D & Spatial Audio) |

---

## 📂 Project Structure
```
RescateVR/
├── Assets/
│   ├── Scenes/          # Escena_Menu, RescateEdificio
│   ├── Scripts/         # GameManager, PlayerCrouch, audio and XR logic
│   ├── Models/          # 3D assets exported from Blender
│   ├── Audio/           # 2D and spatial audio clips
│   └── ...
├── Packages/
├── ProjectSettings/
└── README.md
```
> Adjust the folder tree above to match your actual repository layout.

---

## 📦 How to Build and Install the APK

### Prerequisites
1. **Unity 6.3** installed with the **Android Build Support** module (including Android SDK & NDK Tools and OpenJDK).
2. **Meta Quest Developer Mode** enabled on your headset and via the Meta Quest mobile app.
3. A USB-C cable connected to your PC (or ADB over Wi-Fi configured).

### Building the APK in Unity
1. Open the project in **Unity 6.3**.
2. Go to **File > Build Settings** (or **File > Build Profiles**), select **Android**, and click **Switch Platform**.
3. Ensure the required scenes (`Escena_Menu` and `RescateEdificio`) are added and checked in **Scenes In Build**.
4. Open **Edit > Project Settings > XR Plug-in Management**, go to the **Android** tab, and enable **OpenXR** (and **Meta Quest** feature group / interaction profiles).
5. Check **OpenXR Project Validation** and resolve any blocking issues (`Fix All`).
6. Disable or remove any **XR Device Simulator** objects in the scene hierarchy so they do not interfere with headset tracking.
7. Click **Build** (not *Build And Run* if no device is plugged in yet) and save the output file (e.g., `RescateVR.apk`).

### Installing the APK on Meta Quest
1. Connect your Meta Quest headset to your computer via USB-C and accept the **Allow USB Debugging** prompt inside the headset.
2. Install the APK using **ADB** from a terminal:
   ```bash
   adb install -r path/to/RescateVR.apk
   ```
   *(Alternatively, install the APK via Meta Quest Developer Hub or SideQuest.)*
3. Inside the headset, open the **App Library**, filter by **Unknown Sources**, and launch **RescateVR**.

---

## ⚠️ Known Issues and Future Improvements

### Known Issues
- **Spawn Position Drift After Scene Reload:** When restarting a mission from the results screen, the `XR Origin` can occasionally initialize slightly off from the exterior spawn anchor if `CharacterController` state is not fully reset before repositioning.
- **Tight Corridor Physics:** Rapid movement or physical crouching (`PlayerCrouch`) near doorways and walls can occasionally cause minor collision snagging.
- **Single Mission Layout:** Currently limited to a single building floor plan (`RescateEdificio`) with fixed hazard and victim locations.

### Future Improvements
- **Spawn & State Reset Hardening:** Enforce deterministic exterior spawn alignment and full player state reset (`XR Origin`, `CharacterController`, and held items) upon scene reload.
- **Enhanced VR Feedback:** Add controller haptic feedback when spraying extinguishers, opening doors, and escorting victims, plus improved spatial audio cues for distant fires.
- **Performance Optimization:** Further optimize URP lighting, shadows, and particle effects to maintain a locked 72–90 FPS on standalone Meta Quest hardware.
- **Expanded Scenarios:** Introduce multiple difficulty levels, randomized fire/victim placements, and progressive building layouts.

---

## 🤖 AI Tools Used (Declaration Summary)
During the development of RescateVR, generative AI assistants (**Google Gemini**) were used as a collaborative development aid for:

- **Code Prototyping & Debugging:** Structuring and troubleshooting C# scripts (`GameManager`, audio playback logic, scene state cleanup, and `XR Origin` spawn reset handling).
- **Build & XR Configuration Troubleshooting:** Diagnosing OpenXR Project Validation errors and Android APK build/deployment workflows.
- **Documentation:** Drafting and formatting technical explanations and this `README.md` file.

All AI-generated code suggestions were manually reviewed, adapted to the project's scene hierarchy and Unity APIs, and verified through Play Mode testing and build validation.

---

## 📄 License
Add your license here (e.g., MIT) and include a `LICENSE` file in the repository.
