# AR Anatomy Handoff

## Objective (user request)
- Restore 3-chapter menu: **Digestive System, Human Heart, Skeletal System**.
- Models must appear **only when the printed page is scanned/tracked** (no preview/3D fallback).
- Fix Library layout overlap/clipping.
- Narration must cover all chapters.
- Use grab3d models when a model is needed: https://grab3d.com/
- Verify on device (adb). Use Unity MCP for Unity edits; do not hand-edit Unity YAML/prefabs/scenes.

## Current status
- **Unity editor**: stopped (not in play mode) after last check.
- **Device**: connected via Unity SDK adb `C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe` — `10HD1G0A26003J8` (V2204). Note default `adb` in PATH is old v1.0.40 and had daemon mismatch; use Unity SDK adb.
- **Console**: no compile errors. Only pre-existing CS0618 warnings in `AppShell.cs`, `ARPresenter.cs`, `UIFactory.cs` and MCP websocket noise.
- **APK on disk**: `Builds/ARAnatomy.apk` 80,507,882 bytes, 2026-12-03 06:08 (old 2-chapter build). **Not rebuilt with current changes.**
- **Screenshot verification**: adb screenshots were captured to `problems/lib*.png` / `problems/nav2.png`, but this agent environment cannot visually read images; next model should inspect them directly.

## What was done this session

### Data/content
- `VR/Assets/Resources/Data/anatomy_data.json`: added `skeletal` chapter (page 3, `04_skeletal_system`, `Models/SkeletalSystem`, scale `0.171`, yaw 0, pitch 0, accent `D9CBB4`, 4 organs: skull/ribcage/spine/pelvis with anchors). Chapters now: digestive, heart, skeletal.
- Quiz still has **6 questions, only digestive/heart** — skeletal quiz questions not added yet.
- `VR/Assets/Resources/UI/chapter_skeletal.png`: created from `pic/04_Skeletal_System.jpg` (center-cropped/resized 640x640).
- `VR/Assets/Resources/Models/SkeletalSystem.prefab`: created from imported FBX.
- Skeletal model downloaded from grab3d (CC0): https://grab3d.com/models/anatomy/human-skeleton/ light FBX (`human-skeleton-light.fbx`, ~25.8 MB) saved at `VR/Assets/Art/Models/SkeletalSystem/human-skeleton-light.fbx`. Imported via Unity MCP refresh; renderers=1, bounds size ~(1.05,1.75,0.28), FBX has root rotation 270° on import (normal for FBX). Model scale 0.171 chosen to fit ~0.30m target height.

### Voiceover/narration
- Generated 5 Cartesia clips into `VR/Assets/Resources/Audio/VoiceOvers/`: `chapter_skeletal.wav`, `skeletal_skull.wav`, `skeletal_ribcage.wav`, `skeletal_spine.wav`, `skeletal_pelvis.wav`.
- `tools/generate_voiceovers.py`: added skeletal clip definitions. Key was read from env for generation; **do not persist API keys**.
- Narration wiring already exists: `AppShell.OpenChapter` plays `chapter.narration`; `ARScreen`/organ sheet plays organ narration. Skeletal chapter has narration ids set, so it should work once assets/build are in.

### Scan-only behavior (preview removed)
- `VR/Assets/Scripts/AR/ARPresenter.cs`: removed `IsPreviewing`, `_preview`, `_previewRoot`, `PlacePreview`, `SetPreview`, preview args/branches. `ShowChapter(ChapterData chapter)` now always hides model until tracking; `ResolveParent` returns target anchor or null; `Update` always calls `UpdateTracking`.
- `VR/Assets/Scripts/UI/Screens/ARScreen.cs`: removed 3D/SCAN preview button, preview label/state, "Preview in 3D instead" button, preview status branch. Search overlay opens whenever not tracking; closes on tracking.
- `VR/Assets/Scripts/Core/AppShell.cs`: `OpenChapter(string chapterId)` no preview arg; `RetryLastChapter` calls without preview.

### Library/layout fixes attempted
- `VR/Assets/Scripts/UI/UIEntrance.cs`: added `yield return null` before capturing `_target` anchoredPosition. Reason: entrance was capturing before layout group placed items, causing cards to animate/pile at content origin (suspected cause of clipped/overlapping library cards).
- `VR/Assets/Scripts/UI/Screens/LibraryScreen.cs`: removed per-card `UIEntrance` stagger (kept card build). This avoids layout fighting during scroll/content sizing; simpler and safer.
- **Not visually verified on device after fix** (image input limitation in this environment). Need device screenshot check.

### Settings/progress
- `VR/Assets/Scripts/Core/AppSettings.cs`: `ResetProgress` ids now include `skeletal`.

### Unity scene (via Unity MCP execute_code)
- Added `ImageTarget_SkeletalSystem` by duplicating heart target in active scene, set `mTrackableName` to `04_skeletal_system` via reflection on `ObserverBehaviour` base field, removed `ImageTargetPreview` component. Scene saved. Targets now: `04_skeletal_system, 03_human_heart, 02_digestive_system`.
- **Do not hand-edit scene YAML.** If target needs adjustment, use Unity MCP/Vuforia API carefully (`TargetName` is read-only; `mTrackableName` field was set by reflection in editor script).

## Known issues / risks
1. **Library layout may still be broken on device** — fix was applied but not visually confirmed. Inspect `problems/lib5.png`/`lib6.png` or take fresh screenshots.
2. **Book is still 2-chapter** (`book/build_book.py`/PDF). User asked for 3-chapter menu; book should be regenerated with skeletal page and cover text updated ("Three systems...").
3. **Quiz has no skeletal questions**; add 2+ skeletal questions to `anatomy_data.json`.
4. **Skeletal model scale/orientation not validated on device/page**. Scale 0.171 computed from bounds; grab3d FBX root has 270° import rotation — `ChapterModel` preserves prefab local rotation and applies `modelPitch`; verify it stands upright on target.
5. **No on-page tracking verified with printed page** for any chapter in this session.
6. **Old APK installed on device** may be 2-chapter build; rebuild and install.
7. **CS0618 warnings** remain (FindFirstObjectByType/FindObjectsByType/FindObjectsSortMode obsolete APIs) — non-blocking but easy cleanup.
8. **MainMenuScreen hardcoded initial label** "0 of 2 chapters explored" in Build; OnShow updates dynamically, minor cosmetic.
9. **Card layout fix removed stagger animation** — acceptable tradeoff; can re-add after layout is stable with a safer approach (animate CanvasGroup alpha only, not anchoredPosition).

## Files touched this session (key)
- `VR/Assets/Resources/Data/anatomy_data.json`
- `VR/Assets/Resources/UI/chapter_skeletal.png` (new)
- `VR/Assets/Resources/Models/SkeletalSystem.prefab` (new, Unity-generated)
- `VR/Assets/Art/Models/SkeletalSystem/human-skeleton-light.fbx` (new download)
- `VR/Assets/Resources/Audio/VoiceOvers/chapter_skeletal.wav` (new)
- `VR/Assets/Resources/Audio/VoiceOvers/skeletal_*.wav` (new)
- `VR/Assets/Scripts/AR/ARPresenter.cs`
- `VR/Assets/Scripts/UI/Screens/ARScreen.cs`
- `VR/Assets/Scripts/UI/Screens/LibraryScreen.cs`
- `VR/Assets/Scripts/UI/UIEntrance.cs`
- `VR/Assets/Scripts/Core/AppShell.cs`
- `VR/Assets/Scripts/Core/AppSettings.cs`
- `tools/generate_voiceovers.py`
- Unity scene saved via MCP (added `ImageTarget_SkeletalSystem`)

## TODO / next steps
- [ ] **Inspect current device screenshots** (`problems/lib5.png`, `lib6.png`, `nav2.png`) and/or take fresh adb screenshots; confirm Library shows 3 cards without overlap/clipping.
- [ ] **If Library still broken**: debug layout. Suspects: `UIFactory.Card` holder sizing with `UIFactory.Size(card.transform.parent, height:300f)` inside `VerticalLayoutGroup` on scroll content + `ContentSizeFitter`; `Stretch` on body inside card; `UIEntrance` on screen root may still move whole screen. Consider removing `UIEntrance` from `AppScreen.Create` or making it alpha-only; or ensure layout rebuild before entrance captures.
- [ ] **Add skeletal quiz questions** to `anatomy_data.json` (2+ questions, chapterId `skeletal`).
- [ ] **Rebuild book** in `book/build_book.py`: add skeletal page (page 3 in PDF?), update cover to "Three systems", regenerate `book/Discover-the-Human-Body.pdf` and previews. Keep Vuforia target names/sizes unchanged.
- [ ] **Validate skeletal model on target**: scale/orientation/anchor positions. Adjust `modelScale/modelYaw/modelPitch` and organ anchors in JSON as needed; keep FBX rotation conventions.
- [ ] **Build APK** via Unity MCP `manage_build` (do not edit scripts during build). Output `Builds/ARAnatomy.apk`.
- [ ] **Install and verify on device**: `adb install -r Builds/ARAnatomy.apk`; check menu shows 3 chapters, Library layout OK, AR screen has no preview mode and shows model only on tracked page, organ sheet/narration work for digestive/heart/skeletal, quiz includes skeletal.
- [ ] **Verify on-page tracking with printed page** (user has book/PDF). At minimum confirm image targets are detected; logcat for Vuforia/Unity errors.
- [ ] **Update `PROJECT_STATUS.md`** after verification.
- [ ] Optional cleanup: fix CS0618 obsolete API warnings; remove unused preview-era code/comments.

## Useful commands
```powershell
# Unity SDK adb (preferred)
$adb="C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
& $adb devices
& $adb install -r "C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy\Builds\ARAnatomy.apk"
& $adb shell screencap -p /sdcard/s.png; & $adb pull /sdcard/s.png C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy\problems\s.png

# Generate missing voiceovers (env key required; do not commit key)
$env:CARTESIA_API_KEY="..."
python tools/generate_voiceovers.py chapter_skeletal skeletal_skull skeletal_ribcage skeletal_spine skeletal_pelvis

# Validate anatomy JSON
python -c "import json; d=json.load(open('VR/Assets/Resources/Data/anatomy_data.json',encoding='utf-8-sig')); print([(c['id'],c['pageNumber'],len(c['organs'])) for c in d['chapters']])"
```

## Important constraints/reminders
- Vuforia target names from `VR/Assets/StreamingAssets/Vuforia/VR.xml`: `human`, `02_digestive_system`, `03_human_heart`, `04_skeletal_system` — never invent names.
- Unity MCP for Unity edits; no hand-editing Unity YAML/prefab/scene internals.
- Input System only (`UnityEngine.InputSystem`), not legacy `Input`.
- Preserve FBX root rotations; apply visual rotation on `ModelRoot`.
- Do not recreate working Vuforia config/database.
- No voiceover API key in APK/repo.
- Do not edit scripts under `VR/Assets` while Unity build is running.
- This agent cannot visually read PNG screenshots in-tool; inspect captured files manually or use a model with image input.
