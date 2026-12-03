# Discover the Human Body — AR Anatomy Book
## Development Progress & Audit Log

Project root: `C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy\VR`
Unity project name: `VR`
Log started: 2026-12-02
Last updated: 2026-12-03

> **Path change:** the parent folder was originally named `#`
> (`...\Desktop\unity\#\VR`). The `#` character breaks Unity paths, so the
> parent folder was renamed to `AR-Anatomy` on 2026-12-02.
> New path: `...\Desktop\unity\AR-Anatomy\VR`.

## CURRENT STATUS (2026-12-03)

See also root `HANDOFF.md` for detailed next-model handoff.

### Scope
- Chapters in `anatomy_data.json`: **digestive** (p1, `02_digestive_system`), **heart** (p2, `03_human_heart`), **skeletal** (p3, `04_skeletal_system`).
- `human` chapter retired from app scope; Vuforia DB still contains `human` target but app does not use it.
- Models must appear **only when printed page is tracked** (scan-only). Preview/3D fallback removed in code.

### Implemented in this pass
- Added skeletal chapter data, grab3d skeletal light model (`human-skeleton-light.fbx`, CC0, https://grab3d.com/models/anatomy/human-skeleton/), prefab `Resources/Models/SkeletalSystem.prefab`, chapter image, and 5 Cartesia voiceovers (`chapter_skeletal`, `skeletal_skull/ribcage/spine/pelvis`).
- Added `ImageTarget_SkeletalSystem` in scene via Unity MCP; scene saved. Target name `04_skeletal_system`.
- Removed preview mode from `ARPresenter`/`ARScreen`/`AppShell`; search overlay shown until tracking.
- Library layout fix attempted: `UIEntrance` waits one frame before capturing anchored position; removed per-card entrance in `LibraryScreen`. **Needs device visual verification** (agent env cannot read PNG screenshots).
- `AppSettings.ResetProgress` includes skeletal.

### Not done / verify
- APK not rebuilt after these changes (`Builds/ARAnatomy.apk` is old 2-chapter build, 2026-12-03 06:08).
- Book is still 2-chapter; regenerate `book/build_book.py` / PDF for 3 chapters.
- Quiz has no skeletal questions.
- Skeletal model scale/orientation/anchors not validated on-device with printed target.
- On-page Vuforia tracking not verified in this session.
- Device screenshots captured in `problems/` but not visually inspected by this agent.

---

## STAGE 1 — PROJECT AUDIT (complete)

### Environment
| Item | Value |
|---|---|
| Unity version | 6000.6.7f1 (Unity 6.6) |
| Editor install | `C:\Program Files\Unity\Hub\Editor\6000.6.7f1` |
| Render pipeline | URP 17.6.0 (`com.unity.render-pipelines.universal`) |
| Active build target | StandaloneWindows64 |
| Android module | Installed (`AndroidPlayer`) |
| Input handling | Input System only (`activeInputHandler: 1`) |
| Unity MCP | connected, `VR@f54cde7a97678578` |

### Packages (`Packages/manifest.json`)
- `com.ptc.vuforia.engine` **11.4.4** (local tgz)
- `com.coplaydev.unity-mcp` (git)
- `com.unity.render-pipelines.universal` 17.6.0
- `com.unity.inputsystem` 1.20.1
- `com.unity.ugui` 2.6.0
- (rest: default Unity modules)

### Vuforia state — ALREADY CONFIGURED
- `Assets/Resources/VuforiaConfiguration.asset` — licence key present (Vuforia 11.4.4, EULA 11.4 accepted)
  - `maxSimultaneousImageTargets: 1`
  - `delayedInitialization: 0`, camera focus mode = continuous (2)
  - Video background enabled
- Device database **`VR`**: `Assets/StreamingAssets/Vuforia/VR.dat` + `VR.xml`
- Registered image targets (real names from `VR.xml` — **do not invent others**):

| Target name | Image width/height (Vuforia units) | Planned chapter |
|---|---|---|
| `human` | 1.000000 × 0.663576 | Human Body |
| `02_digestive_system` | 1.000000 × 0.663576 | Digestive System |
| `03_human_heart` | 1.000000 × 0.664901 | Circulatory / Heart |
| `04_skeletal_system` | 1.000000 × 0.664901 | (extra target — unused / optional bonus) |

- Target artwork copies: `Assets/Editor/Vuforia/ImageTargetTextures/VR/*.jpg`
- The user's `pic` folder is **empty** — target images were identified from
  the Vuforia dataset itself instead.

### Scene state — essentially empty
- Only scene: `Assets/Scenes/SampleScene.unity` (URP blank template)
- Scene contents: `Directional Light`, `Global Volume`
- **No** `ARCamera`, no `ImageTarget` objects, no Canvas / EventSystem, no scripts,
  no prefabs, no audio, no models.
- `EditorBuildSettings` contains only SampleScene.

### Project settings to fix later
- `defaultScreenOrientation: 4` (AutoRotation) → must be **Portrait** (0)
- `companyName: DefaultCompany`, `productName: VR` → rename for release
- `applicationIdentifier.Android: com.UnityTechnologies.com.unity.template.urpblank` → must change
- `AndroidMinSdkVersion: 26`, target SDK auto → OK
- No camera permission / Vuforia Android permissions configured yet

### Assets already present
- `Assets/Art/Models/HumanBody/human-body-full-light.fbx`  ← downloaded
- `Assets/Art/Models/DigestiveSystem/digestive-system-light.fbx` ← downloaded
- `Assets/Art/Models/Heart/human-heart-cutaway-light.fbx` ← downloaded
- `Assets/Editor/Migration/AddVuforiaEnginePackage.cs` (Vuforia auto-added)

### Console
Clean — only two benign MCP websocket reconnect logs, **no compile errors**.

---

## 3D MODEL SOURCING (grab3d.com, CC0)

Current app uses 3 chapters. Models are from grab3d (CC0 where provided by source page).

| Chapter | Source page | File | Notes |
|---|---|---|---|
| Digestive | https://grab3d.com/models/anatomy/digestive-system/ | `Assets/Art/Models/DigestiveSystem/digestive-system-light.fbx` | In use |
| Heart | https://grab3d.com/models/anatomy/human-heart-cutaway/ | `Assets/Art/Models/Heart/human-heart-cutaway-light.fbx` | In use; heavy mesh, verify mobile perf |
| Skeletal | https://grab3d.com/models/anatomy/human-skeleton/ | `Assets/Art/Models/SkeletalSystem/human-skeleton-light.fbx` (~25.8 MB) | Added 2026-12-03; prefab `Resources/Models/SkeletalSystem.prefab` |

Retired from app scope (asset may remain on disk): Human Body mannequin `human-body-full-light.fbx`.

### Honest asset notes
1. Heart cutaway light is large (~400k tris historically noted) — verify/deciamte for mobile if needed.
2. Skeletal FBX imports with root rotation (270° observed); `ChapterModel` preserves prefab rotation and applies model pitch/yaw. Validate on device.
3. Anatomical accuracy should be verified against chapter copy before final delivery.
4. Single-mesh models rely on marker anchors/hints for selection.

---

## STAGE LOG (high level)

- [x] Audit existing project
- [x] Core app architecture/screens/scripts present
- [x] Vuforia targets configured (`VR` DB)
- [x] Digestive/Heart/Skeletal chapters wired in data and scene targets
- [x] Scan-only AR path in code (no preview fallback)
- [x] Skeletal model downloaded from grab3d and imported
- [x] Chapter/organ voiceovers generated offline (Cartesia) into `Resources/Audio/VoiceOvers`
- [ ] Library layout regression fully verified/fixed on device
- [ ] Book regenerated for 3 chapters
- [ ] Skeletal quiz questions added
- [ ] APK rebuilt and installed after latest changes
- [ ] On-device verification: menu, library layout, scan-only tracking, organ sheets, narration, quiz

## OPEN QUESTIONS / BLOCKERS
1. **Library layout**: fix applied but not visually verified on device; inspect `problems/lib*.png` and retest.
2. **Skeletal fit**: validate model scale/yaw/pitch and organ anchors on printed `04_skeletal_system` target.
3. **Book/PDF**: `book/build_book.py` still produces 2-chapter book; needs skeletal page + cover update.
4. **Quiz**: no skeletal questions in `anatomy_data.json`.
5. **Performance**: heart model remains heavy; profile on target device if frame drops occur.
