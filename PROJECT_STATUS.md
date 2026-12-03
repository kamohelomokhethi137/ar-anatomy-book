# AR Anatomy Book — Project Status

**Project:** Discover the Human Body (Android AR anatomy book)  
**Project root:** `C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy`  
**Unity project:** `VR\` (Unity 6000.6.7f1, URP 17.6.0, Vuforia 11.4.4)  
**Status snapshot:** 2026-12-03  
**GitHub:** https://github.com/kamohelomokhethi137/ar-anatomy-book (public)  
**Latest APK:** `Builds/ARAnatomy.apk` — 2026-12-03 07:49, 89,245,055 bytes, `com.discoverhumanbody.ar`, arm64-v8a, minSdk 29, targetSdk 36.

---

## 1. Snapshot

| Area | Status | Notes |
|---|---|---|
| Scope | **3 chapters** | Digestive, Heart, Skeletal — one printed page each. |
| Vuforia setup | **Done** | Three image targets in `ARLearningScene`: `02_digestive_system`, `03_human_heart`, `04_skeletal_system`. |
| AR runtime | **Done, device-verified** | Models appear only while the page is tracked. Heart and skeletal pages tracked and rendered on the phone. |
| Models | **Done** | `DigestiveSystem.prefab` (24 split meshes), `Heart.prefab`, `SkeletalSystem.prefab`; all grab3d CC0. |
| UI | **Done, device-verified** | Library shows three cards with no overlap; menu reports "0 of 3 chapters". |
| Audio | **Done** | 18 Cartesia clips: 3 chapter intros + 15 organ narrations. |
| Quiz / progress | **Done** | 15 organs, 8 questions covering all three systems; progress in PlayerPrefs. |
| Book | **Done** | `book/Discover-the-Human-Body.pdf`, A4, 5 pages (cover + 3 chapters + printing notes). |
| Android build | **Done** | 07:49 APK built; install pending because the phone disconnected. |

---

## 2. What Has Been Done

### 2.1 Project / environment
- Unity project at `...\Desktop\unity\AR-Anatomy\VR`; Unity MCP drives editor work.
- Device `10HD1G0A26003J8` (V2204, Android 12) used via the Unity SDK adb.

### 2.2 Vuforia / image targets
- Database: `Assets/StreamingAssets/Vuforia/VR.dat` + `VR.xml`.
- Authoritative target names/sizes (do not invent):

| Target name | Width x Height | Chapter |
|---|---:|---|
| `02_digestive_system` | 1.0 x 0.663576 | Digestive System (page 1) |
| `03_human_heart` | 1.0 x 0.664901 | Heart (page 2) |
| `04_skeletal_system` | — | Skeletal System (page 3) |

- The retired `human` target remains in the database but is not used or in the scene.

### 2.3 Models
- `Assets/Art/Models/DigestiveSystem/digestive-system-light.fbx` — split into 24 selectable meshes.
- `Assets/Art/Models/Heart/human-heart-cutaway-light.fbx` — ~400k tris, single mesh.
- `Assets/Art/Models/SkeletalSystem/human-skeleton-light.fbx` — single mesh, ~1.75 m tall at scale 1.
- Prefabs in `Assets/Resources/Models/`; scales: digestive 0.5, heart 2.6, skeletal 0.171 (all land near 0.3 m on the page).
- Hotspot anchors are stored as 0..1 fractions of model bounds, so they survive FBX rotation and uniform scale.

### 2.4 UI / UX
- Palette `UITheme`: ink `0B0908`, bone `F5EDE1`, accent `E2543F`, success `8FBF9F`, warning `E3B269`.
- Library cards: tall rows, colour spine, thumbnail, page chip, status badge, CTA.
- AR HUD: status pill, chapter title, RESET, organ chip strip, organ sheet, narration toggle.
- No preview/3D fallback; the "Searching for page" overlay is the only non-tracked state.

### 2.5 Content / data
- `Assets/Resources/Data/anatomy_data.json`: **3 chapters**, **15 organs** (6/5/4), **8 quiz questions** (digestive 3, heart 3, skeletal 2).
- Quiz shows all 8 questions so every system is covered.

### 2.6 Audio
- `tools/generate_voiceovers.py` calls Cartesia (`sonic-3.6`), key supplied via `CARTESIA_API_KEY` and never stored.
- 18 WAVs in `VR/Assets/Resources/Audio/VoiceOvers/`; `AudioManager` ducks music and falls back to procedural audio.

### 2.7 Printable book
- `book/Discover-the-Human-Body.pdf` — A4, 5 pages: cover, digestive, heart, skeletal, printing notes.
- Illustrations are the same `pic/` images the Vuforia dataset was built from, printed at 170 mm width, uncropped.
- Rebuild: `python book/build_book.py`; previews render to `book/preview/`.

### 2.8 Android build
- Package `com.discoverhumanbody.ar`, portrait, ARM64 only, OpenGL ES 3, minSdk 29 (Vuforia requirement).
- 07:37 build installed and checked on device:
  - menu shows "0 of 3 chapters explored";
  - library shows three cards at 300 px height with no overlap;
  - heart page tracked → heart model anchored on the page;
  - skeletal page tracked → skeleton model anchored on the page;
  - quiz runs (6 questions at that point).
- 07:49 build adds the skeletal thumbnail import fix and the 8-question quiz. Not yet installed — phone disconnected from USB at ~07:52.
- Building with Gradle can fail on a locked `libc++_shared.so` in the CMake obj dir; deleting that directory and rebuilding clears it.

---

## 3. Known Issues / Open Items

1. **Latest APK not installed** — phone was unplugged before `adb install`. Reinstall when reconnected.
2. **Skeletal thumbnail fix unverified on device** — importer changed to Sprite; editor confirmed `Resources.Load<Sprite>` resolves.
3. **Heart mesh is ~400k tris** — heavy for low-end phones; decimation still not done.
4. **Digestive ghost-skin transparency** looks opaque in some renders; not blocking.
5. **Audio import settings are Unity defaults** (Vorbis 44.1 kHz); 22 kHz mono would shrink the APK.
6. **Never edit scripts while an Android build runs** — a mid-build recompile cancels the player build.

---

## 4. Next Steps

1. Reconnect the phone and install `Builds/ARAnatomy.apk`.
2. Confirm the skeletal card thumbnail and an 8-question quiz on device.
3. Print the 5-page book at 100% and re-check tracking for all three pages in good lighting.
4. Optional: decimate the heart mesh, lower audio quality, fix CS0618 warnings.

---

## 5. Key Files / Paths

| Purpose | Path |
|---|---|
| This status file | `PROJECT_STATUS.md` |
| Session handoff | `HANDOFF.md` |
| Earlier audit log | `docs/PROGRESS.md` |
| Book source images | `pic/` |
| Book generator / PDF | `book/build_book.py`, `book/Discover-the-Human-Body.pdf` |
| Voiceover generator | `tools/generate_voiceovers.py` |
| Main scene | `VR/Assets/Scenes/ARLearningScene.unity` |
| Vuforia DB | `VR/Assets/StreamingAssets/Vuforia/VR.xml`, `VR.dat` |
| App data | `VR/Assets/Resources/Data/anatomy_data.json` |
| Chapter prefabs | `VR/Assets/Resources/Models/*.prefab` |
| Voiceover clips | `VR/Assets/Resources/Audio/VoiceOvers/*.wav` |
| UI scripts | `VR/Assets/Scripts/UI/*`, `VR/Assets/Scripts/UI/Screens/*` |

---

## 6. Constraints / Guardrails

- **Use Unity MCP for Unity work.** Do not hand-edit Unity YAML/prefab/scene internals.
- **Do not recreate working Vuforia config or invent target names.** Use `VR.xml` names exactly.
- **Do not claim per-organ raycasting on single combined meshes.** Use anchor hotspots.
- **Input System only** (`activeInputHandler: 1`): use `UnityEngine.InputSystem`.
- **Preserve FBX root rotations;** apply visual rotation on `ModelRoot`.
- Keep changes data-driven where possible (`anatomy_data.json`).
- **Build only with the editor idle:** no script edits during a player build.
