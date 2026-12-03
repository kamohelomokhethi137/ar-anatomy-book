# AR Anatomy Book — Project Status

**Project:** Discover the Human Body (Android AR anatomy book)  
**Project root:** `C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy`  
**Unity project:** `VR\` (Unity 6000.6.7f1, URP 17.6.0, Vuforia 11.4.4)  
**Status snapshot:** 2026-12-03  
**Latest verified APK:** `Builds/ARAnatomy.apk` — 2026-12-03 01:06, 79,528,439 bytes, `com.discoverhumanbody.ar`, minSdk 29, targetSdk 36, arm64-v8a, OpenGL ES 3 only.

---

## 1. Snapshot

| Area | Status | Notes |
|---|---|---|
| Scope | **2 chapters** | Human body chapter retired; digestive + heart only. |
| Vuforia setup | **Done** | `ARLearningScene` has ARCamera, `ImageTarget_DigestiveSystem`, `ImageTarget_HumanHeart`; `ImageTarget_HumanBody` deleted. |
| AR runtime | **Done, device-tested** | Preview mode verified on device; on-page tracking needs a printed page. |
| Models | **Done** | `DigestiveSystem.prefab`, `Heart.prefab`; human body prefab deleted. |
| UI | **Done, new look** | Warm anatomical palette, screen entrances, drifting cells, pulsing indicators. |
| Audio | **Done** | 13 Cartesia voiceovers generated offline into `Resources/Audio/VoiceOvers/`. |
| Quiz / progress | **Done** | 11 organs, 6 questions; progress persistence in PlayerPrefs. |
| Book | **Done** | `book/Discover-the-Human-Body.pdf`, A4, 4 pages (cover + 2 chapters + notes). |
| Android build | **Verified once** | 01:06 APK installed on `10HD1G0A26003J8` and checked; rebuild after UI/audio pass pending. |

---

## 2. What Has Been Done

### 2.1 Project / environment
- Project lives at `...\Desktop\unity\AR-Anatomy\VR` (renamed away from `#`).
- Unity MCP drives editor work; `adb` targets device `10HD1G0A26003J8` (V2204).

### 2.2 Vuforia / image targets
- Database: `Assets/StreamingAssets/Vuforia/VR.dat` + `VR.xml`.
- Authoritative target names/sizes (do not invent):

| Target name | Width x Height | Chapter |
|---|---:|---|
| `02_digestive_system` | 1.0 x 0.663576 | Digestive System (page 1) |
| `03_human_heart` | 1.0 x 0.664901 | Heart (page 2) |

- `human` and `04_skeletal_system` exist in the database but are unused; the `human` ImageTarget was removed from the scene.

### 2.3 Models
- `Assets/Art/Models/DigestiveSystem/digestive-system-light.fbx`, split into 24 selectable meshes.
- `Assets/Art/Models/Heart/human-heart-cutaway-light.fbx`.
- Prefabs: `Assets/Resources/Models/DigestiveSystem.prefab`, `Heart.prefab` (human body prefab deleted).
- `ChapterModel` builds bounds from mesh data (`MeshFilter` / `SkinnedMeshRenderer` through `worldToLocalMatrix`), so hotspot anchors sit on the mesh.
- Hotspot markers use `marker.BaseScale = diameter`; visible at ~5 cm model scale.

### 2.4 UI / UX
- Palette (`UITheme`): ink `0B0908`, bone text `F5EDE1`, arterial accent `E2543F`, sage success `8FBF9F`, amber warning `E3B269`; gradient top `1B1210`.
- Token used for text on accent: `UITheme.OnAccent` (`1C0C08`).
- `UIEntrance` fades/lifts screens and staggers library cards (70 ms apart).
- `BackdropCells` drifts soft radial cells behind every screen; `PulseUI` breathes the status dot, menu glow and scan icon.
- AR HUD: status pill + pulsing dot, chapter title/page, SCAN/3D toggle, RESET, organ chip strip, organ sheet with narration toggle.

### 2.5 Content / data
- `Assets/Resources/Data/anatomy_data.json`: **2 chapters**, **11 organs** (digestive 6, heart 5), **6 quiz questions**.
- Digestive page 1 (accent `E3B269`), heart page 2 (accent `E2543F`).
- Narration ids match generated clips exactly.

### 2.6 Audio
- `tools/generate_voiceovers.py` calls Cartesia `POST /tts/bytes` (`sonic-3.6`, voice `47c38ca4-5f35-497b-b1a3-415245fb35e1`, WAV 44.1 kHz mono).
- API key is read from `CARTESIA_API_KEY` and was never written to the project.
- 13 clips in `VR/Assets/Resources/Audio/VoiceOvers/` (2 chapter intros + 11 organ clips), 8.3–11.9 s each.
- Cartesia streams WAVs with `0xFFFFFFFF` chunk sizes; the generator rewrites the RIFF/data sizes so Unity imports them.
- `AudioManager` loads `Audio/VoiceOvers/<id>`, ducks music, and falls back to `ProceduralAudio` if a clip is missing.
- Chapter intro narration plays from `AppShell.OpenChapter`; organ narration from the organ sheet.

### 2.7 Printable book
- `book/Discover-the-Human-Body.pdf` — A4, 4 pages: cover, digestive, heart, printing notes (503 KB).
- Illustrations are the same `pic/` JPEGs the Vuforia dataset was built from, printed 170 x 113 mm, uncropped.
- Rebuild: `python book/build_book.py`; previews render to `book/preview/page1..4.png`.

### 2.8 Android build
- Package `com.discoverhumanbody.ar`, product `Discover the Human Body`, Portrait, ARM64 only, minSdk 29 (Vuforia hard requirement), targetSdk 36, OpenGL ES 3 only.
- `Builds/ARAnatomy.apk` at 01:06 installed and run on the phone: preview model correctly sized with six small hotspots, scan mode shows the search overlay, no crashes in logcat.
- A newer build including the 2-chapter scope, UI redesign and voiceovers is building as of this snapshot.

---

## 3. Known Issues / Open Items

1. **On-page tracking not yet observed by me.** Screenshots so far were taken with the phone flat on a desk. Needs the printed book held under the camera.
2. **Heart mesh is 399,999 tris** — heavy for mobile but runs; decimation still not done.
3. **Digestive ghost-skin transparency** looks opaque in some renders; not blocking.
4. **Heart/human-body anchor tuning** was done against the retired human body; heart anchors were re-checked in preview, on-page check pending.
5. **Audio import settings are Unity defaults** (Vorbis, 44.1 kHz, quality 1). Fine for size, but 22 kHz mono would shrink the APK further.
6. **Never edit scripts while an Android build runs** — a mid-build recompile cancels the player build (`TaskCanceledException`).

---

## 4. Next Steps

1. Install the new APK and verify menu, library (2 cards), AR preview, organ sheet, narration and quiz on device.
2. Print the 4-page book and confirm on-page tracking for both chapters.
3. Optional: reduce audio sample rate/quality, decimate heart mesh.
4. Update the report/assignment notes with honest caveats.

---

## 5. Key Files / Paths

| Purpose | Path |
|---|---|
| This status file | `PROJECT_STATUS.md` |
| Earlier audit/progress log | `docs/PROGRESS.md` |
| Preview renders | `docs/previews/` |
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
